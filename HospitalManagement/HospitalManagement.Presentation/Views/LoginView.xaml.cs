using System.Windows;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Presentation.ViewModels;

namespace HospitalManagement.Presentation.Views;

public partial class LoginView : Window
{
    private readonly LoginViewModel _viewModel;

    public LoginView(LoginViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = viewModel;
        viewModel.LoginSuccessful += OnLoginSuccessful;
    }

    private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (sender is System.Windows.Controls.PasswordBox passwordBox)
        {
            _viewModel.Password = passwordBox.Password;
        }
    }

    private void OnLoginSuccessful(object? sender, User user)
    {
        var mainWindow = new MainWindow(user);
        mainWindow.Show();
        Close();
    }
}

