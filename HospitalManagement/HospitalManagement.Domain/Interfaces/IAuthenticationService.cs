using HospitalManagement.Domain.Entities;

namespace HospitalManagement.Domain.Interfaces;

public interface IAuthenticationService
{
    Task<User?> AuthenticateAsync(string username, string password);
    Task<bool> ChangePasswordAsync(int userId, string oldPassword, string newPassword);
    Task<bool> ResetPasswordAsync(int userId, string newPassword);
    User? CurrentUser { get; }
    bool IsAuthenticated { get; }
    void Logout();
}

