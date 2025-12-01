using System.Windows.Controls;
using HospitalManagement.Presentation.ViewModels;

namespace HospitalManagement.Presentation.Views;

public partial class AppointmentView : UserControl
{
    public AppointmentView(AppointmentViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}

