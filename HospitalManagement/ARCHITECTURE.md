# Architecture Documentation

## SOLID Principles Implementation

### 1. Single Responsibility Principle (SRP)
Each class has a single, well-defined responsibility:

- **`XmlRepository<T>`**: Only responsible for XML data persistence
- **`AuthenticationService`**: Only handles authentication logic
- **`PatientService`**: Only manages patient business logic
- **`AppointmentService`**: Only handles appointment-related operations
- **`DashboardService`**: Only calculates dashboard metrics

### 2. Open/Closed Principle (OCP)
The system is open for extension but closed for modification:

- **`IExportStrategy`**: New export formats can be added without modifying existing code
  - `PdfExportStrategy` and `CsvExportStrategy` extend the interface
  - Future: `ExcelExportStrategy`, `JsonExportStrategy` can be added easily

- **`IRepository<T>`**: Can swap XML implementation for database without changing business logic

### 3. Liskov Substitution Principle (LSP)
Derived classes can replace base classes:

- All repository implementations (`XmlRepository<T>`) can be used wherever `IRepository<T>` is expected
- All export strategies can be used interchangeably via `IExportStrategy`

### 4. Interface Segregation Principle (ISP)
Clients should not depend on interfaces they don't use:

- **`IRepository<T>`**: Generic interface for basic CRUD operations
- **`IAppointmentService`**: Specific interface for appointment operations
- **`IAuthenticationService`**: Focused interface for authentication only
- **`IPasswordHasher`**: Single-purpose interface for password operations

### 5. Dependency Inversion Principle (DIP)
Depend on abstractions, not concretions:

- ViewModels depend on `IUnitOfWork`, `IAuthenticationService`, not concrete implementations
- Services depend on `IRepository<T>`, not `XmlRepository<T>`
- Business logic is decoupled from data access layer

## Design Patterns Implementation

### 1. Repository Pattern
**Purpose**: Abstract data access layer

**Implementation**:
- `IRepository<T>` interface defines data operations
- `XmlRepository<T>` implements XML-based persistence
- Easy to replace with database implementation (SQL Server, SQLite)

**Benefits**:
- Separation of concerns
- Testability (can mock repositories)
- Easy to swap data storage mechanism

**Location**: `HospitalManagement.Data/Repositories/XmlRepository.cs`

### 2. Unit of Work Pattern
**Purpose**: Manage transactions and coordinate repositories

**Implementation**:
- `IUnitOfWork` interface aggregates all repositories
- `XmlUnitOfWork` provides access to all entity repositories
- Ensures consistent data operations

**Benefits**:
- Single point of access to repositories
- Transaction management
- Consistent data operations

**Location**: `HospitalManagement.Data/Repositories/XmlUnitOfWork.cs`

### 3. Factory Pattern
**Purpose**: Create objects without specifying exact classes

**Implementation**:
- `ExportStrategyFactory` creates appropriate export strategy based on type
- Returns `IExportStrategy` implementation

**Benefits**:
- Encapsulates object creation
- Easy to add new export types
- Centralized creation logic

**Location**: `HospitalManagement.Data/ExportStrategies/ExportStrategyFactory.cs`

### 4. Strategy Pattern
**Purpose**: Define family of algorithms and make them interchangeable

**Implementation**:
- `IExportStrategy` interface defines export algorithm
- `PdfExportStrategy` and `CsvExportStrategy` implement different export formats
- Client code uses strategy without knowing implementation details

**Benefits**:
- Runtime algorithm selection
- Easy to add new strategies
- Eliminates conditional statements

**Location**: `HospitalManagement.Data/ExportStrategies/`

### 5. Command Pattern
**Purpose**: Encapsulate requests as objects

**Implementation**:
- `RelayCommand` implements `ICommand` interface
- Commands encapsulate actions and can be bound to UI
- Supports async operations

**Benefits**:
- Decouples UI from business logic
- Enables undo/redo functionality
- Command binding in XAML

**Location**: `HospitalManagement.Presentation/Commands/RelayCommand.cs`

### 6. Observer Pattern
**Purpose**: Define one-to-many dependency between objects

**Implementation**:
- `INotificationService` maintains list of observers
- `INotificationObserver` defines observer interface
- Observers are notified of state changes

**Benefits**:
- Loose coupling between subject and observers
- Dynamic subscription/unsubscription
- Broadcast notifications

**Location**: `HospitalManagement.Business/Services/NotificationService.cs`

### 7. MVVM Pattern
**Purpose**: Separate UI from business logic

**Implementation**:
- **Model**: Domain entities (`Patient`, `Appointment`, etc.)
- **View**: XAML files (`PatientView.xaml`, `DashboardView.xaml`, etc.)
- **ViewModel**: Business logic and data binding (`PatientViewModel`, `DashboardViewModel`, etc.)

**Benefits**:
- Testability (ViewModels can be unit tested)
- Maintainability (separation of concerns)
- Reusability (ViewModels can be reused)

**Location**: `HospitalManagement.Presentation/Views/` and `ViewModels/`

## Layer Architecture

### Domain Layer
- **Entities**: Domain models (Patient, Appointment, User, etc.)
- **Interfaces**: Contracts for repositories and services
- **No dependencies**: Pure domain logic

### Data Layer
- **Repositories**: XML-based data access
- **Services**: Infrastructure services (password hashing)
- **Strategies**: Export implementations
- **Dependencies**: Domain layer only

### Business Layer
- **Services**: Business logic implementation
- **Dependencies**: Domain and Data layers

### Presentation Layer
- **Views**: XAML UI definitions
- **ViewModels**: Presentation logic
- **Commands**: UI command implementations
- **Converters**: Value converters for data binding
- **Dependencies**: All other layers

## Data Flow

1. **User Action** → View triggers Command
2. **Command** → Executes ViewModel method
3. **ViewModel** → Calls Business Service
4. **Business Service** → Uses Repository via UnitOfWork
5. **Repository** → Persists to XML
6. **Response** → Flows back through layers
7. **ViewModel** → Updates properties (INotifyPropertyChanged)
8. **View** → Updates UI via data binding

## Extension Points

### Adding New Export Format
1. Implement `IExportStrategy`
2. Add to `ExportStrategyFactory`
3. No changes needed in business logic

### Switching to Database
1. Implement `IRepository<T>` with database
2. Implement `IUnitOfWork` with database
3. Update dependency injection
4. Business logic remains unchanged

### Adding New Feature
1. Add entity to Domain layer
2. Add repository to Data layer
3. Add service to Business layer
4. Add ViewModel and View to Presentation layer

## Testing Strategy

### Unit Testing
- ViewModels can be tested independently
- Services can be tested with mocked repositories
- Repositories can be tested with in-memory data

### Integration Testing
- Test complete workflows
- Test data persistence
- Test UI interactions

## Performance Considerations

- **Lazy Loading**: Repositories load data on demand
- **Caching**: Consider adding caching layer for frequently accessed data
- **Async Operations**: All data operations are async
- **XML Optimization**: For large datasets, consider migrating to database

## Security Considerations

- **Password Hashing**: SHA256 hashing (consider bcrypt for production)
- **Role-Based Access**: UI elements hidden based on user role
- **Data Validation**: Input validation in ViewModels
- **Encryption**: Consider encrypting sensitive XML data

