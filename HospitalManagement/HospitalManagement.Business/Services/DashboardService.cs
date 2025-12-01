using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Interfaces;

namespace HospitalManagement.Business.Services;

public class DashboardService
{
    private readonly IUnitOfWork _unitOfWork;

    public DashboardService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<int> GetTotalPatientsAsync()
    {
        var patients = await _unitOfWork.Patients.GetAllAsync();
        return patients.Count();
    }

    public async Task<int> GetTodayAppointmentsCountAsync()
    {
        var today = DateTime.Today;
        var appointments = await _unitOfWork.Appointments.GetAllAsync();
        return appointments.Count(a => a.Date.Date == today);
    }

    public async Task<Dictionary<AppointmentStatus, int>> GetAppointmentStatusDistributionAsync()
    {
        var appointments = await _unitOfWork.Appointments.GetAllAsync();
        return appointments
            .GroupBy(a => a.Status)
            .ToDictionary(g => g.Key, g => g.Count());
    }

    public async Task<Dictionary<string, int>> GetMonthlyAppointmentCountAsync()
    {
        var appointments = await _unitOfWork.Appointments.GetAllAsync();
        var startDate = DateTime.Today.AddMonths(-6);
        
        return appointments
            .Where(a => a.Date >= startDate)
            .GroupBy(a => a.Date.ToString("yyyy-MM"))
            .OrderBy(g => g.Key)
            .ToDictionary(g => g.Key, g => g.Count());
    }

    public async Task<int> GetNewPatientsThisWeekAsync()
    {
        var weekStart = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
        var patients = await _unitOfWork.Patients.GetAllAsync();
        return patients.Count(p => p.CreatedDate >= weekStart);
    }
}

