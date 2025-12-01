using System.Collections.ObjectModel;
using System.Windows.Input;
using HospitalManagement.Business.Services;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Interfaces;
using HospitalManagement.Presentation.Commands;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;

namespace HospitalManagement.Presentation.ViewModels;

public class DashboardViewModel : BaseViewModel
{
    private readonly DashboardService _dashboardService;
    private int _totalPatients;
    private int _todayAppointments;
    private int _newPatientsThisWeek;
    private Dictionary<AppointmentStatus, int> _statusDistribution = new();

    public DashboardViewModel(DashboardService dashboardService)
    {
        _dashboardService = dashboardService;
        RefreshCommand = new RelayCommand(async _ => await LoadDashboardAsync());
        MonthlyAppointmentSeries = new ObservableCollection<ISeries>();
        StatusDistributionSeries = new ObservableCollection<ISeries>();
        
        _ = LoadDashboardAsync();
    }

    public int TotalPatients
    {
        get => _totalPatients;
        set => SetProperty(ref _totalPatients, value);
    }

    public int TodayAppointments
    {
        get => _todayAppointments;
        set => SetProperty(ref _todayAppointments, value);
    }

    public int NewPatientsThisWeek
    {
        get => _newPatientsThisWeek;
        set => SetProperty(ref _newPatientsThisWeek, value);
    }

    public ObservableCollection<ISeries> MonthlyAppointmentSeries { get; }
    public ObservableCollection<ISeries> StatusDistributionSeries { get; }

    public ICommand RefreshCommand { get; }

    private async Task LoadDashboardAsync()
    {
        TotalPatients = await _dashboardService.GetTotalPatientsAsync();
        TodayAppointments = await _dashboardService.GetTodayAppointmentsCountAsync();
        NewPatientsThisWeek = await _dashboardService.GetNewPatientsThisWeekAsync();
        
        var statusDist = await _dashboardService.GetAppointmentStatusDistributionAsync();
        _statusDistribution = statusDist;
        
        UpdateCharts();
    }

    private void UpdateCharts()
    {
        // Update monthly appointments chart
        Task.Run(async () =>
        {
            var monthlyData = await _dashboardService.GetMonthlyAppointmentCountAsync();
            App.Current.Dispatcher.Invoke(() =>
            {
                MonthlyAppointmentSeries.Clear();
                if (monthlyData.Any())
                {
                    MonthlyAppointmentSeries.Add(new ColumnSeries<int>
                    {
                        Values = monthlyData.Values.ToArray(),
                        Name = "Appointments"
                    });
                }
            });
        });

        // Update status distribution chart
        App.Current.Dispatcher.Invoke(() =>
        {
            StatusDistributionSeries.Clear();
            if (_statusDistribution.Any())
            {
                StatusDistributionSeries.Add(new PieSeries<int>
                {
                    Values = _statusDistribution.Values.ToArray(),
                    Name = "Status Distribution"
                });
            }
        });
    }
}

