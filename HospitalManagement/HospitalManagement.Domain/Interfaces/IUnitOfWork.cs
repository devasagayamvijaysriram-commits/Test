using HospitalManagement.Domain.Entities;

namespace HospitalManagement.Domain.Interfaces;

// Unit of Work Pattern
public interface IUnitOfWork : IDisposable
{
    IRepository<User> Users { get; }
    IRepository<Patient> Patients { get; }
    IRepository<Doctor> Doctors { get; }
    IRepository<Appointment> Appointments { get; }
    IRepository<DoctorNote> DoctorNotes { get; }
    IRepository<ClinicSettings> ClinicSettings { get; }
    
    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}

