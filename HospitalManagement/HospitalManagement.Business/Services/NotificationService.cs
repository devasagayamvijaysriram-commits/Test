using HospitalManagement.Domain.Interfaces;

namespace HospitalManagement.Business.Services;

// Observer Pattern Implementation
public class NotificationService : INotificationService
{
    private readonly List<INotificationObserver> _observers = new();

    public void Subscribe(INotificationObserver observer)
    {
        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
        }
    }

    public void Unsubscribe(INotificationObserver observer)
    {
        _observers.Remove(observer);
    }

    public void Notify(string message, NotificationType type)
    {
        foreach (var observer in _observers)
        {
            observer.OnNotification(message, type);
        }
    }
}

