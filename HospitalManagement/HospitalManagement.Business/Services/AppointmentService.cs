using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Interfaces;

namespace HospitalManagement.Business.Services;

// Service Layer for Appointment Business Logic
public class AppointmentService : IAppointmentService
{
    private readonly IUnitOfWork _unitOfWork;

    public AppointmentService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> IsTimeSlotAvailableAsync(int doctorId, DateTime date, TimeSpan time)
    {
        var appointments = await _unitOfWork.Appointments.GetAllAsync();
        var conflictingAppointment = appointments.FirstOrDefault(a =>
            a.DoctorId == doctorId &&
            a.Date.Date == date.Date &&
            a.Time == time &&
            a.Status != AppointmentStatus.Cancelled);

        return conflictingAppointment == null;
    }

    public async Task<IEnumerable<Appointment>> GetAppointmentsByDateAsync(DateTime date)
    {
        var appointments = await _unitOfWork.Appointments.GetAllAsync();
        return appointments.Where(a => a.Date.Date == date.Date);
    }

    public async Task<IEnumerable<Appointment>> GetAppointmentsByDoctorAsync(int doctorId, DateTime date)
    {
        var appointments = await _unitOfWork.Appointments.GetAllAsync();
        return appointments.Where(a => a.DoctorId == doctorId && a.Date.Date == date.Date);
    }

    public async Task<IEnumerable<Appointment>> GetTodayAppointmentsAsync(int? doctorId = null)
    {
        var today = DateTime.Today;
        var appointments = await _unitOfWork.Appointments.GetAllAsync();
        
        var todayAppointments = appointments.Where(a => a.Date.Date == today);
        
        if (doctorId.HasValue)
        {
            todayAppointments = todayAppointments.Where(a => a.DoctorId == doctorId.Value);
        }

        return todayAppointments;
    }
}

