using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Interfaces;

namespace HospitalManagement.Business.Services;

public class PatientService
{
    private readonly IUnitOfWork _unitOfWork;

    public PatientService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<Patient>> SearchPatientsAsync(string searchTerm)
    {
        var allPatients = await _unitOfWork.Patients.GetAllAsync();
        
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return allPatients;
        }

        searchTerm = searchTerm.ToLower();
        return allPatients.Where(p =>
            p.Name.ToLower().Contains(searchTerm) ||
            p.Phone.Contains(searchTerm) ||
            p.PatientId.ToString().Contains(searchTerm));
    }

    public async Task<Patient> CreatePatientAsync(Patient patient)
    {
        return await _unitOfWork.Patients.AddAsync(patient);
    }

    public async Task UpdatePatientAsync(Patient patient)
    {
        await _unitOfWork.Patients.UpdateAsync(patient);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeletePatientAsync(int patientId)
    {
        await _unitOfWork.Patients.DeleteAsync(patientId);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<Patient?> GetPatientByIdAsync(int patientId)
    {
        return await _unitOfWork.Patients.GetByIdAsync(patientId);
    }
}

