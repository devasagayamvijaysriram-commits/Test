using System.Windows.Controls;
using HospitalManagement.Presentation.ViewModels;

namespace HospitalManagement.Presentation.Views;

public partial class PatientView : UserControl
{
    public PatientView(PatientViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}

