using System.Windows;
using HospitalManagement.Business.Services;
using HospitalManagement.Data.Repositories;
using HospitalManagement.Data.Services;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Interfaces;
using HospitalManagement.Presentation.Views;

namespace HospitalManagement.Presentation;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Initialize default admin user if not exists
        InitializeDefaultData();

        // Show login window
        var unitOfWork = new XmlUnitOfWork();
        var passwordHasher = new BCryptPasswordHasher();
        var notificationService = new NotificationService();
        var loginViewModel = new ViewModels.LoginViewModel(
            new AuthenticationService(unitOfWork, passwordHasher),
            notificationService);
        var loginWindow = new Views.LoginView(loginViewModel);
        loginWindow.Show();
        MainWindow = loginWindow;
    }

    private void Application_Startup(object sender, StartupEventArgs e)
    {
        // Handled in OnStartup
    }

    private void InitializeDefaultData()
    {
        IUnitOfWork unitOfWork = new XmlUnitOfWork();
        IPasswordHasher passwordHasher = new BCryptPasswordHasher();

        var users = unitOfWork.Users.GetAllAsync().Result;
        if (!users.Any())
        {
            // Create default admin user
            var adminUser = new User
            {
                Username = "admin",
                PasswordHash = passwordHasher.HashPassword("admin123"),
                Role = UserRole.Admin
            };
            unitOfWork.Users.AddAsync(adminUser).Wait();

            // Create default doctor
            var doctor = new Doctor
            {
                Name = "Dr. John Doe",
                Specialization = "General Medicine",
                Timings = "9:00 AM - 5:00 PM"
            };
            unitOfWork.Doctors.AddAsync(doctor).Wait();

            // Create default clinic settings
            var settings = new ClinicSettings
            {
                ClinicName = "City Clinic",
                Address = "123 Main Street",
                Phone = "123-456-7890",
                Email = "info@clinic.com"
            };
            unitOfWork.ClinicSettings.AddAsync(settings).Wait();
            unitOfWork.SaveChangesAsync().Wait();
        }
    }
}

