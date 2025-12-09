using ApiProject.Models;

namespace ApiProject.Services;

public interface INotificationService
{
    Task<Notification> CreateNotificationAsync(string title, string message, NotificationType type, string recipientEmail, int? appointmentId = null);
    Task<List<Notification>> GetNotificationsByEmailAsync(string email);
    Task<Notification> MarkAsReadAsync(int notificationId);
}

public class NotificationService : INotificationService
{
    private static List<Notification> _notifications = new List<Notification>();
    private static int _nextId = 1;

    public async Task<Notification> CreateNotificationAsync(string title, string message, NotificationType type, string recipientEmail, int? appointmentId = null)
    {
        var notification = new Notification
        {
            Id = _nextId++,
            Title = title,
            Message = message,
            Type = type,
            RecipientEmail = recipientEmail,
            AppointmentId = appointmentId,
            CreatedAt = DateTime.Now
        };

        _notifications.Add(notification);
        
        // Burada gerçek bir bildirim servisi (email, SMS, push notification vb.) entegre edilebilir
        Console.WriteLine($"Bildirim oluşturuldu: {title} - {recipientEmail}");
        
        return await Task.FromResult(notification);
    }

    public async Task<List<Notification>> GetNotificationsByEmailAsync(string email)
    {
        var notifications = _notifications
            .Where(n => n.RecipientEmail.Equals(email, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(n => n.CreatedAt)
            .ToList();

        return await Task.FromResult(notifications);
    }

    public async Task<Notification> MarkAsReadAsync(int notificationId)
    {
        var notification = _notifications.FirstOrDefault(n => n.Id == notificationId);
        if (notification != null)
        {
            notification.IsRead = true;
            notification.ReadAt = DateTime.Now;
        }

        return await Task.FromResult(notification!);
    }
}

