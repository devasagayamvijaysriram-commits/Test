using System.Linq;
using System.Windows;
using System.Windows.Input;
using HospitalManagement.Business.Services;
using HospitalManagement.Data.Repositories;
using HospitalManagement.Data.Services;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Interfaces;
using HospitalManagement.Presentation.Commands;
using HospitalManagement.Presentation.Views;

namespace HospitalManagement.Presentation.ViewModels;

public class MainViewModel : BaseViewModel
{
    private readonly User _currentUser;
    private readonly IUnitOfWork _unitOfWork;
    private object? _currentView;

    public MainViewModel(User currentUser)
    {
        _currentUser = currentUser;
        
        // Initialize services
        _unitOfWork = new XmlUnitOfWork();
        var passwordHasher = new BCryptPasswordHasher();
        var authService = new AuthenticationService(_unitOfWork, passwordHasher);
        var notificationService = new NotificationService();
        var appointmentService = new AppointmentService(_unitOfWork);
        var patientService = new PatientService(_unitOfWork);
        var dashboardService = new DashboardService(_unitOfWork);

        // Commands
        NavigateToDashboardCommand = new RelayCommand(_ => CurrentView = new DashboardView(new DashboardViewModel(dashboardService)));
        NavigateToPatientsCommand = new RelayCommand(_ => CurrentView = new PatientView(new PatientViewModel(patientService)));
        NavigateToAppointmentsCommand = new RelayCommand(_ => CurrentView = new AppointmentView(new AppointmentViewModel(_unitOfWork, appointmentService)));
        
        if (_currentUser.Role == UserRole.Doctor)
        {
            var doctor = _unitOfWork.Doctors.FindAsync(d => d.UserId == _currentUser.UserId).Result.FirstOrDefault();
            if (doctor != null)
            {
                NavigateToDoctorNotesCommand = new RelayCommand(_ => 
                    CurrentView = new DoctorNotesView(new DoctorNotesViewModel(_unitOfWork, appointmentService, doctor.DoctorId)));
            }
        }
        
        NavigateToSettingsCommand = new RelayCommand(_ => CurrentView = new SettingsView());
        LogoutCommand = new RelayCommand(_ => Logout());

        // Set initial view
        CurrentView = new DashboardView(new DashboardViewModel(dashboardService));
    }

    public User CurrentUser => _currentUser;

    public bool ShowDoctorNotes => _currentUser.Role == UserRole.Doctor;
    public bool ShowSettings => _currentUser.Role == UserRole.Admin;

    public object? CurrentView
    {
        get => _currentView;
        set => SetProperty(ref _currentView, value);
    }

    public ICommand NavigateToDashboardCommand { get; }
    public ICommand NavigateToPatientsCommand { get; }
    public ICommand NavigateToAppointmentsCommand { get; }
    public ICommand? NavigateToDoctorNotesCommand { get; }
    public ICommand NavigateToSettingsCommand { get; }
    public ICommand LogoutCommand { get; }

    private void Logout()
    {
        var loginWindow = new LoginView(new LoginViewModel(
            new AuthenticationService(_unitOfWork, new BCryptPasswordHasher()),
            new NotificationService()));
        loginWindow.Show();
        Application.Current.MainWindow?.Close();
        Application.Current.MainWindow = loginWindow;
    }
}

