namespace HospitalManagement.Domain.Entities;

public class Doctor
{
    public int DoctorId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public string Timings { get; set; } = string.Empty;
    public int? UserId { get; set; } // Link to User if doctor has login
}

