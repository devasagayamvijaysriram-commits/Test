using System.Collections.ObjectModel;
using System.Windows.Input;
using HospitalManagement.Business.Services;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Interfaces;
using HospitalManagement.Presentation.Commands;

namespace HospitalManagement.Presentation.ViewModels;

public class AppointmentViewModel : BaseViewModel
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAppointmentService _appointmentService;
    private ObservableCollection<Appointment> _appointments = new();
    private ObservableCollection<Doctor> _doctors = new();
    private ObservableCollection<Patient> _patients = new();
    private Appointment? _selectedAppointment;
    private Doctor? _selectedDoctor;
    private DateTime _selectedDate = DateTime.Today;
    private bool _isEditMode;

    public AppointmentViewModel(IUnitOfWork unitOfWork, IAppointmentService appointmentService)
    {
        _unitOfWork = unitOfWork;
        _appointmentService = appointmentService;
        LoadCommand = new RelayCommand(async _ => await LoadAppointmentsAsync());
        AddCommand = new RelayCommand(_ => AddNewAppointment());
        EditCommand = new RelayCommand(_ => EditAppointment(), _ => SelectedAppointment != null);
        SaveCommand = new RelayCommand(async _ => await SaveAppointmentAsync(), _ => SelectedAppointment != null);
        CancelCommand = new RelayCommand(_ => CancelEdit());
        DeleteCommand = new RelayCommand(async _ => await DeleteAppointmentAsync(), _ => SelectedAppointment != null);
        
        _ = InitializeAsync();
    }

    public ObservableCollection<Appointment> Appointments
    {
        get => _appointments;
        set => SetProperty(ref _appointments, value);
    }

    public ObservableCollection<Doctor> Doctors
    {
        get => _doctors;
        set => SetProperty(ref _doctors, value);
    }

    public ObservableCollection<Patient> Patients
    {
        get => _patients;
        set => SetProperty(ref _patients, value);
    }

    public Appointment? SelectedAppointment
    {
        get => _selectedAppointment;
        set => SetProperty(ref _selectedAppointment, value);
    }

    public Doctor? SelectedDoctor
    {
        get => _selectedDoctor;
        set
        {
            SetProperty(ref _selectedDoctor, value);
            _ = LoadAppointmentsAsync();
        }
    }

    public DateTime SelectedDate
    {
        get => _selectedDate;
        set
        {
            SetProperty(ref _selectedDate, value);
            _ = LoadAppointmentsAsync();
        }
    }

    public bool IsEditMode
    {
        get => _isEditMode;
        set => SetProperty(ref _isEditMode, value);
    }

    public ICommand LoadCommand { get; }
    public ICommand AddCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }
    public ICommand DeleteCommand { get; }

    private async Task InitializeAsync()
    {
        var doctors = await _unitOfWork.Doctors.GetAllAsync();
        Doctors = new ObservableCollection<Doctor>(doctors);

        var patients = await _unitOfWork.Patients.GetAllAsync();
        Patients = new ObservableCollection<Patient>(patients);

        await LoadAppointmentsAsync();
    }

    private async Task LoadAppointmentsAsync()
    {
        IEnumerable<Appointment> appointments;
        
        if (SelectedDoctor != null)
        {
            appointments = await _appointmentService.GetAppointmentsByDoctorAsync(SelectedDoctor.DoctorId, SelectedDate);
        }
        else
        {
            appointments = await _appointmentService.GetAppointmentsByDateAsync(SelectedDate);
        }

        Appointments = new ObservableCollection<Appointment>(appointments);
    }

    private void AddNewAppointment()
    {
        SelectedAppointment = new Appointment
        {
            Date = SelectedDate,
            Status = AppointmentStatus.Scheduled
        };
        IsEditMode = true;
    }

    private void EditAppointment()
    {
        if (SelectedAppointment != null)
        {
            IsEditMode = true;
        }
    }

    private async Task SaveAppointmentAsync()
    {
        if (SelectedAppointment == null) return;

        // Check time slot availability
        if (!await _appointmentService.IsTimeSlotAvailableAsync(
            SelectedAppointment.DoctorId,
            SelectedAppointment.Date,
            SelectedAppointment.Time))
        {
            // Handle conflict - could show message
            return;
        }

        if (SelectedAppointment.AppointmentId == 0)
        {
            await _unitOfWork.Appointments.AddAsync(SelectedAppointment);
        }
        else
        {
            await _unitOfWork.Appointments.UpdateAsync(SelectedAppointment);
        }

        await _unitOfWork.SaveChangesAsync();
        IsEditMode = false;
        await LoadAppointmentsAsync();
    }

    private async Task DeleteAppointmentAsync()
    {
        if (SelectedAppointment != null)
        {
            await _unitOfWork.Appointments.DeleteAsync(SelectedAppointment.AppointmentId);
            await _unitOfWork.SaveChangesAsync();
            await LoadAppointmentsAsync();
            SelectedAppointment = null;
        }
    }

    private void CancelEdit()
    {
        IsEditMode = false;
        SelectedAppointment = null;
    }
}

