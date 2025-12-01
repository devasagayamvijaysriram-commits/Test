using System.Windows.Input;
using HospitalManagement.Business.Services;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Interfaces;
using HospitalManagement.Presentation.Commands;

namespace HospitalManagement.Presentation.ViewModels;

public class LoginViewModel : BaseViewModel
{
    private readonly IAuthenticationService _authService;
    private readonly INotificationService _notificationService;
    private string _username = string.Empty;
    private string _password = string.Empty;
    private bool _isLoading;

    public LoginViewModel(IAuthenticationService authService, INotificationService notificationService)
    {
        _authService = authService;
        _notificationService = notificationService;
        LoginCommand = new RelayCommand(async _ => await LoginAsync(), _ => !IsLoading && !string.IsNullOrWhiteSpace(Username));
    }

    public string Username
    {
        get => _username;
        set => SetProperty(ref _username, value);
    }

    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    public ICommand LoginCommand { get; }
    public event EventHandler<User>? LoginSuccessful;

    private async Task LoginAsync()
    {
        IsLoading = true;
        try
        {
            var user = await _authService.AuthenticateAsync(Username, Password);
            if (user != null)
            {
                _notificationService.Notify("Login successful!", NotificationType.Success);
                LoginSuccessful?.Invoke(this, user);
            }
            else
            {
                _notificationService.Notify("Invalid username or password", NotificationType.Error);
            }
        }
        finally
        {
            IsLoading = false;
        }
    }
}

