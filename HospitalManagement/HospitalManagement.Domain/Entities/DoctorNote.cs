namespace HospitalManagement.Domain.Entities;

public class DoctorNote
{
    public int NoteId { get; set; }
    public int AppointmentId { get; set; }
    public string Symptoms { get; set; } = string.Empty;
    public string Diagnosis { get; set; } = string.Empty;
    public string Prescription { get; set; } = string.Empty;
    public string? VitalSigns { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
}

