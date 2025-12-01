namespace HospitalManagement.Domain.Interfaces;

// Strategy Pattern for password hashing
public interface IPasswordHasher
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string hash);
}

