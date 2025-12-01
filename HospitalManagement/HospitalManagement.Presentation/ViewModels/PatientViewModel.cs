using System.Collections.ObjectModel;
using System.Windows.Input;
using HospitalManagement.Business.Services;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Presentation.Commands;

namespace HospitalManagement.Presentation.ViewModels;

public class PatientViewModel : BaseViewModel
{
    private readonly PatientService _patientService;
    private ObservableCollection<Patient> _patients = new();
    private Patient? _selectedPatient;
    private string _searchTerm = string.Empty;
    private bool _isEditMode;

    public PatientViewModel(PatientService patientService)
    {
        _patientService = patientService;
        SearchCommand = new RelayCommand(async _ => await SearchPatientsAsync());
        AddCommand = new RelayCommand(_ => AddNewPatient());
        EditCommand = new RelayCommand(_ => EditPatient(), _ => SelectedPatient != null);
        DeleteCommand = new RelayCommand(async _ => await DeletePatientAsync(), _ => SelectedPatient != null);
        SaveCommand = new RelayCommand(async _ => await SavePatientAsync(), _ => SelectedPatient != null);
        CancelCommand = new RelayCommand(_ => CancelEdit());
        
        _ = LoadPatientsAsync();
    }

    public ObservableCollection<Patient> Patients
    {
        get => _patients;
        set => SetProperty(ref _patients, value);
    }

    public Patient? SelectedPatient
    {
        get => _selectedPatient;
        set => SetProperty(ref _selectedPatient, value);
    }

    public string SearchTerm
    {
        get => _searchTerm;
        set => SetProperty(ref _searchTerm, value);
    }

    public bool IsEditMode
    {
        get => _isEditMode;
        set => SetProperty(ref _isEditMode, value);
    }

    public ICommand SearchCommand { get; }
    public ICommand AddCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    private async Task LoadPatientsAsync()
    {
        var patients = await _patientService.SearchPatientsAsync(string.Empty);
        Patients = new ObservableCollection<Patient>(patients);
    }

    private async Task SearchPatientsAsync()
    {
        var patients = await _patientService.SearchPatientsAsync(SearchTerm);
        Patients = new ObservableCollection<Patient>(patients);
    }

    private void AddNewPatient()
    {
        SelectedPatient = new Patient();
        IsEditMode = true;
    }

    private void EditPatient()
    {
        if (SelectedPatient != null)
        {
            IsEditMode = true;
        }
    }

    private async Task SavePatientAsync()
    {
        if (SelectedPatient == null) return;

        if (SelectedPatient.PatientId == 0)
        {
            await _patientService.CreatePatientAsync(SelectedPatient);
        }
        else
        {
            await _patientService.UpdatePatientAsync(SelectedPatient);
        }

        IsEditMode = false;
        await LoadPatientsAsync();
    }

    private async Task DeletePatientAsync()
    {
        if (SelectedPatient != null)
        {
            await _patientService.DeletePatientAsync(SelectedPatient.PatientId);
            await LoadPatientsAsync();
            SelectedPatient = null;
        }
    }

    private void CancelEdit()
    {
        IsEditMode = false;
        SelectedPatient = null;
    }
}

