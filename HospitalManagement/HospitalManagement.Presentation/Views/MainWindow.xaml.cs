using System.Windows;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Presentation.ViewModels;

namespace HospitalManagement.Presentation.Views;

public partial class MainWindow : Window
{
    public MainWindow(User currentUser)
    {
        InitializeComponent();
        DataContext = new MainViewModel(currentUser);
    }
}

