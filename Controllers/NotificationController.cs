using ApiProject.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationController : ControllerBase
{
    private readonly INotificationService _notificationService;
    private readonly ILogger<NotificationController> _logger;

    public NotificationController(INotificationService notificationService, ILogger<NotificationController> logger)
    {
        _notificationService = notificationService;
        _logger = logger;
    }

    /// <summary>
    /// E-posta adresine göre bildirimleri getirir
    /// </summary>
    [HttpGet("email/{email}")]
    public async Task<ActionResult<List<Models.Notification>>> GetNotificationsByEmail(string email)
    {
        try
        {
            var notifications = await _notificationService.GetNotificationsByEmailAsync(email);
            return Ok(notifications);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Bildirimler getirilirken hata oluştu");
            return StatusCode(500, "Bildirimler getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Okunmamış bildirimleri getirir
    /// </summary>
    [HttpGet("email/{email}/unread")]
    public async Task<ActionResult<List<Models.Notification>>> GetUnreadNotifications(string email)
    {
        try
        {
            var notifications = await _notificationService.GetNotificationsByEmailAsync(email);
            var unreadNotifications = notifications.Where(n => !n.IsRead).ToList();
            return Ok(unreadNotifications);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Okunmamış bildirimler getirilirken hata oluştu");
            return StatusCode(500, "Okunmamış bildirimler getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Bildirimi okundu olarak işaretler
    /// </summary>
    [HttpPut("{id}/read")]
    public async Task<ActionResult<Models.Notification>> MarkAsRead(int id)
    {
        try
        {
            var notification = await _notificationService.MarkAsReadAsync(id);
            if (notification == null)
                return NotFound($"ID: {id} olan bildirim bulunamadı");

            return Ok(notification);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Bildirim okundu olarak işaretlenirken hata oluştu");
            return StatusCode(500, "Bildirim okundu olarak işaretlenirken bir hata oluştu");
        }
    }
}

