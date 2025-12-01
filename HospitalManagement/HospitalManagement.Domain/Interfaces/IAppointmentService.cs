using HospitalManagement.Domain.Entities;

namespace HospitalManagement.Domain.Interfaces;

public interface IAppointmentService
{
    Task<bool> IsTimeSlotAvailableAsync(int doctorId, DateTime date, TimeSpan time);
    Task<IEnumerable<Appointment>> GetAppointmentsByDateAsync(DateTime date);
    Task<IEnumerable<Appointment>> GetAppointmentsByDoctorAsync(int doctorId, DateTime date);
    Task<IEnumerable<Appointment>> GetTodayAppointmentsAsync(int? doctorId = null);
}

