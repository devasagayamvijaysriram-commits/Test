using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Interfaces;
using HospitalManagement.Presentation.Commands;

namespace HospitalManagement.Presentation.ViewModels;

public class DoctorNotesViewModel : BaseViewModel
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAppointmentService _appointmentService;
    private readonly int _doctorId;
    private ObservableCollection<Appointment> _todayAppointments = new();
    private Appointment? _selectedAppointment;
    private DoctorNote? _currentNote;
    private bool _isEditMode;

    public DoctorNotesViewModel(IUnitOfWork unitOfWork, IAppointmentService appointmentService, int doctorId)
    {
        _unitOfWork = unitOfWork;
        _appointmentService = appointmentService;
        _doctorId = doctorId;
        LoadCommand = new RelayCommand(async _ => await LoadTodayAppointmentsAsync());
        SaveNoteCommand = new RelayCommand(async _ => await SaveNoteAsync(), _ => SelectedAppointment != null);
        MarkCompletedCommand = new RelayCommand(async _ => await MarkAppointmentCompletedAsync(), _ => SelectedAppointment != null);
        
        _ = LoadTodayAppointmentsAsync();
    }

    public ObservableCollection<Appointment> TodayAppointments
    {
        get => _todayAppointments;
        set => SetProperty(ref _todayAppointments, value);
    }

    public Appointment? SelectedAppointment
    {
        get => _selectedAppointment;
        set
        {
            SetProperty(ref _selectedAppointment, value);
            if (value != null)
            {
                _ = LoadNoteForAppointmentAsync(value.AppointmentId);
            }
        }
    }

    public DoctorNote? CurrentNote
    {
        get => _currentNote;
        set => SetProperty(ref _currentNote, value);
    }

    public bool IsEditMode
    {
        get => _isEditMode;
        set => SetProperty(ref _isEditMode, value);
    }

    public ICommand LoadCommand { get; }
    public ICommand SaveNoteCommand { get; }
    public ICommand MarkCompletedCommand { get; }

    private async Task LoadTodayAppointmentsAsync()
    {
        var appointments = await _appointmentService.GetTodayAppointmentsAsync(_doctorId);
        TodayAppointments = new ObservableCollection<Appointment>(
            appointments.Where(a => a.Status == AppointmentStatus.Scheduled));
    }

    private async Task LoadNoteForAppointmentAsync(int appointmentId)
    {
        var notes = await _unitOfWork.DoctorNotes.FindAsync(n => n.AppointmentId == appointmentId);
        CurrentNote = notes.FirstOrDefault() ?? new DoctorNote { AppointmentId = appointmentId };
        IsEditMode = true;
    }

    private async Task SaveNoteAsync()
    {
        if (CurrentNote == null || SelectedAppointment == null) return;

        if (CurrentNote.NoteId == 0)
        {
            await _unitOfWork.DoctorNotes.AddAsync(CurrentNote);
        }
        else
        {
            await _unitOfWork.DoctorNotes.UpdateAsync(CurrentNote);
        }

        await _unitOfWork.SaveChangesAsync();
        IsEditMode = false;
    }

    private async Task MarkAppointmentCompletedAsync()
    {
        if (SelectedAppointment == null) return;

        SelectedAppointment.Status = AppointmentStatus.Completed;
        await _unitOfWork.Appointments.UpdateAsync(SelectedAppointment);
        await _unitOfWork.SaveChangesAsync();
        await LoadTodayAppointmentsAsync();
    }
}

