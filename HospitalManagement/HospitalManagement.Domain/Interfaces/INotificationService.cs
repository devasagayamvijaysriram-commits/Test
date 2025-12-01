namespace HospitalManagement.Domain.Interfaces;

// Observer Pattern for notifications
public interface INotificationService
{
    void Subscribe(INotificationObserver observer);
    void Unsubscribe(INotificationObserver observer);
    void Notify(string message, NotificationType type);
}

public interface INotificationObserver
{
    void OnNotification(string message, NotificationType type);
}

public enum NotificationType
{
    Info,
    Success,
    Warning,
    Error
}

