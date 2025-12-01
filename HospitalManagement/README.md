# Hospital Management System

A comprehensive WPF desktop application for managing clinic operations including appointments, patient registrations, and doctor consultation notes.

## Architecture

This application follows **SOLID principles** and implements several **design patterns**:

### SOLID Principles
- **Single Responsibility**: Each class has one reason to change
- **Open/Closed**: Open for extension, closed for modification
- **Liskov Substitution**: Interfaces can be substituted with implementations
- **Interface Segregation**: Clients depend only on interfaces they use
- **Dependency Inversion**: Depend on abstractions, not concretions

### Design Patterns Implemented
1. **Repository Pattern**: Abstract data access layer
2. **Unit of Work Pattern**: Manages transactions and repositories
3. **Factory Pattern**: Creates export strategies
4. **Strategy Pattern**: Different export formats (PDF, CSV)
5. **Command Pattern**: UI commands (RelayCommand)
6. **Observer Pattern**: Notification system
7. **MVVM Pattern**: Model-View-ViewModel architecture

## Project Structure

```
HospitalManagement/
├── HospitalManagement.Domain/          # Domain entities and interfaces
│   ├── Entities/                      # Domain models
│   └── Interfaces/                    # Repository and service interfaces
├── HospitalManagement.Data/           # Data access layer
│   ├── Repositories/                  # XML repository implementations
│   ├── Services/                      # Password hashing service
│   └── ExportStrategies/              # Export strategy implementations
├── HospitalManagement.Business/       # Business logic layer
│   └── Services/                      # Business services
└── HospitalManagement.Presentation/   # WPF UI layer
    ├── Views/                         # XAML views
    ├── ViewModels/                    # MVVM view models
    ├── Commands/                      # Command implementations
    └── Converters/                    # Value converters
```

## Features

### 1. User Authentication
- Login with username/password
- Three user roles:
  - **Admin**: Full system access
  - **Receptionist**: Patient & appointment management
  - **Doctor**: View schedule and add consultation notes
- Encrypted password storage
- Admin can reset passwords

### 2. Patient Management
- Add/Edit/Delete patient profiles
- Search by name, phone, or ID
- Patient fields:
  - Full name, Age, Gender
  - Phone, Email, Address
  - Medical history
- Auto-generated patient IDs
- Form validation

### 3. Appointment Scheduling
- Create and manage appointments
- View today's appointments
- Calendar view (daily/weekly)
- Filter by doctor
- Time slot conflict detection
- Appointment statuses: Scheduled, Completed, Cancelled

### 4. Doctor Consultation Notes
- View today's appointments
- Add consultation notes:
  - Symptoms
  - Diagnosis
  - Prescription
  - Vital signs (optional)
- Mark appointments as completed

### 5. Dashboard
- Key metrics:
  - Total patients
  - Today's appointments
  - New patients this week
- Charts:
  - Monthly appointment count (Bar Chart)
  - Appointment status distribution (Pie Chart)

### 6. Reports/Export
- Export visit reports to PDF
- Export appointment lists
- Export patient lists
- Print support

### 7. Settings (Admin Only)
- Configure clinic information
- Manage doctor profiles
- Set doctor timings
- Backup/Restore database

## Technology Stack

- **.NET 8.0** - Framework
- **WPF** - UI Framework
- **MVVM Pattern** - Architecture
- **MaterialDesignInXAML** - UI Components
- **LiveCharts2** - Charting library
- **XML** - Data storage
- **Entity Framework Core** - ORM abstraction (for future database migration)

## Getting Started

### Prerequisites
- .NET 8.0 SDK
- Visual Studio 2022 or later (or any IDE supporting .NET 8.0)

### Default Login Credentials
- **Username**: `admin`
- **Password**: `admin123`
- **Role**: Admin

### Building the Project

1. Clone or download the repository
2. Open `HospitalManagement.sln` in Visual Studio
3. Restore NuGet packages
4. Build the solution (Ctrl+Shift+B)
5. Run the application (F5)

### Data Storage

The application uses XML files for data persistence. Data files are stored in the `Data` folder:
- `Users.xml` - User accounts
- `Patients.xml` - Patient records
- `Doctors.xml` - Doctor profiles
- `Appointments.xml` - Appointment records
- `DoctorNotes.xml` - Consultation notes
- `ClinicSettings.xml` - Clinic configuration

## Usage

1. **Login**: Use default admin credentials or create new users
2. **Dashboard**: View system metrics and charts
3. **Patients**: Add and manage patient records
4. **Appointments**: Schedule and manage appointments
5. **Doctor Notes**: (Doctor role) Add consultation notes for appointments
6. **Settings**: (Admin only) Configure system settings

## Design Patterns Details

### Repository Pattern
- `IRepository<T>` interface defines data access operations
- `XmlRepository<T>` implements XML-based persistence
- Easy to swap for database implementation

### Unit of Work Pattern
- `IUnitOfWork` manages all repositories
- Ensures consistent data operations
- Simplifies transaction management

### Strategy Pattern
- `IExportStrategy` for different export formats
- `PdfExportStrategy` and `CsvExportStrategy` implementations
- `ExportStrategyFactory` creates appropriate strategy

### Command Pattern
- `RelayCommand` implements `ICommand`
- Decouples UI actions from business logic
- Enables command binding in XAML

### Observer Pattern
- `INotificationService` for system notifications
- Observers subscribe to receive notifications
- Used for user feedback (success, error messages)

## Future Enhancements

- Database migration (SQL Server, SQLite)
- Email notifications
- Appointment reminders
- Advanced reporting
- Multi-language support
- Cloud backup integration

## License

This project is created for educational and demonstration purposes.

## Contributing

This is a demonstration project following SOLID principles and design patterns. Feel free to use it as a reference for your own projects.

