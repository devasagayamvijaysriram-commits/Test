using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Interfaces;

namespace HospitalManagement.Data.Repositories;

// Unit of Work Pattern Implementation
public class XmlUnitOfWork : IUnitOfWork
{
    private readonly string _dataPath;
    private IRepository<User>? _users;
    private IRepository<Patient>? _patients;
    private IRepository<Doctor>? _doctors;
    private IRepository<Appointment>? _appointments;
    private IRepository<DoctorNote>? _doctorNotes;
    private IRepository<ClinicSettings>? _clinicSettings;

    public XmlUnitOfWork(string dataPath = "Data")
    {
        _dataPath = dataPath;
        if (!Directory.Exists(_dataPath))
        {
            Directory.CreateDirectory(_dataPath);
        }
    }

    public IRepository<User> Users => 
        _users ??= new XmlRepository<User>(Path.Combine(_dataPath, "Users.xml"));

    public IRepository<Patient> Patients => 
        _patients ??= new XmlRepository<Patient>(Path.Combine(_dataPath, "Patients.xml"));

    public IRepository<Doctor> Doctors => 
        _doctors ??= new XmlRepository<Doctor>(Path.Combine(_dataPath, "Doctors.xml"));

    public IRepository<Appointment> Appointments => 
        _appointments ??= new XmlRepository<Appointment>(Path.Combine(_dataPath, "Appointments.xml"));

    public IRepository<DoctorNote> DoctorNotes => 
        _doctorNotes ??= new XmlRepository<DoctorNote>(Path.Combine(_dataPath, "DoctorNotes.xml"));

    public IRepository<ClinicSettings> ClinicSettings => 
        _clinicSettings ??= new XmlRepository<ClinicSettings>(Path.Combine(_dataPath, "ClinicSettings.xml"));

    public Task<int> SaveChangesAsync()
    {
        // XML repositories save immediately, so this is a no-op
        return Task.FromResult(0);
    }

    public Task BeginTransactionAsync()
    {
        // XML doesn't support transactions, but we implement for interface compliance
        return Task.CompletedTask;
    }

    public Task CommitTransactionAsync()
    {
        return Task.CompletedTask;
    }

    public Task RollbackTransactionAsync()
    {
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        // Cleanup if needed
    }
}

