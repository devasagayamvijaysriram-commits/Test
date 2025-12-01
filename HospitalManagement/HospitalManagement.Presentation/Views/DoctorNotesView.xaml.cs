using System.Windows.Controls;
using HospitalManagement.Presentation.ViewModels;

namespace HospitalManagement.Presentation.Views;

public partial class DoctorNotesView : UserControl
{
    public DoctorNotesView(DoctorNotesViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}

