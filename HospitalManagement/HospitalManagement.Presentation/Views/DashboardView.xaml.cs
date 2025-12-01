using System.Windows.Controls;
using HospitalManagement.Presentation.ViewModels;

namespace HospitalManagement.Presentation.Views;

public partial class DashboardView : UserControl
{
    public DashboardView(DashboardViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}

