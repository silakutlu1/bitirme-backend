using ApiProject.Models;
using ApiProject.Models.DTOs;
using ApiProject.Services;

namespace ApiProject.Services;

public interface IAppointmentService
{
    Task<List<Appointment>> GetAllAppointmentsAsync();
    Task<Appointment?> GetAppointmentByIdAsync(int id);
    Task<Appointment> CreateAppointmentAsync(AppointmentCreateDto dto);
    Task<Appointment?> UpdateAppointmentAsync(int id, AppointmentUpdateDto dto);
    Task<bool> DeleteAppointmentAsync(int id);
    Task<List<Appointment>> GetAppointmentsByStudentEmailAsync(string email);
    Task<List<Appointment>> GetAppointmentsByTeacherEmailAsync(string email);
}

public class AppointmentService : IAppointmentService
{
    private static List<Appointment> _appointments = new List<Appointment>();
    private static int _nextId = 1;
    private readonly INotificationService _notificationService;

    public AppointmentService(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    public async Task<List<Appointment>> GetAllAppointmentsAsync()
    {
        return await Task.FromResult(_appointments.OrderByDescending(a => a.CreatedAt).ToList());
    }

    public async Task<Appointment?> GetAppointmentByIdAsync(int id)
    {
        return await Task.FromResult(_appointments.FirstOrDefault(a => a.Id == id));
    }

    public async Task<Appointment> CreateAppointmentAsync(AppointmentCreateDto dto)
    {
        var appointment = new Appointment
        {
            Id = _nextId++,
            StudentName = dto.StudentName,
            StudentEmail = dto.StudentEmail,
            StudentPhone = dto.StudentPhone,
            StudentNumber = dto.StudentNumber,
            TeacherName = dto.TeacherName,
            TeacherEmail = dto.TeacherEmail,
            AppointmentDate = dto.AppointmentDate,
            AppointmentTime = dto.AppointmentTime,
            Subject = dto.Subject,
            RequestReason = dto.RequestReason,
            Status = AppointmentStatus.Pending,
            CreatedAt = DateTime.Now
        };

        _appointments.Add(appointment);

        // Öğrenciye bildirim gönder
        await _notificationService.CreateNotificationAsync(
            "Randevu Talebi Oluşturuldu",
            $"Sayın {appointment.StudentName}, {appointment.AppointmentDate:dd.MM.yyyy} tarihinde {appointment.AppointmentTime:hh\\:mm} saatinde {appointment.TeacherName} hocasına randevu talebiniz oluşturulmuştur. Hocanızın onayını bekliyor.",
            NotificationType.AppointmentCreated,
            appointment.StudentEmail,
            appointment.Id
        );

        // Hocaya bildirim gönder
        await _notificationService.CreateNotificationAsync(
            "Yeni Randevu Talebi",
            $"Sayın {appointment.TeacherName}, {appointment.StudentName} ({appointment.StudentNumber}) öğrencisi {appointment.AppointmentDate:dd.MM.yyyy} tarihinde {appointment.AppointmentTime:hh\\:mm} saatinde randevu talebinde bulunmuştur. Konu: {appointment.Subject}",
            NotificationType.AppointmentCreated,
            appointment.TeacherEmail,
            appointment.Id
        );

        return await Task.FromResult(appointment);
    }

    public async Task<Appointment?> UpdateAppointmentAsync(int id, AppointmentUpdateDto dto)
    {
        var appointment = _appointments.FirstOrDefault(a => a.Id == id);
        if (appointment == null)
            return null;

        // Öğrenci bilgileri güncelleme
        if (dto.StudentName != null) appointment.StudentName = dto.StudentName;
        if (dto.StudentEmail != null) appointment.StudentEmail = dto.StudentEmail;
        if (dto.StudentPhone != null) appointment.StudentPhone = dto.StudentPhone;
        if (dto.StudentNumber != null) appointment.StudentNumber = dto.StudentNumber;

        // Hoca bilgileri güncelleme
        if (dto.TeacherName != null) appointment.TeacherName = dto.TeacherName;
        if (dto.TeacherEmail != null) appointment.TeacherEmail = dto.TeacherEmail;

        // Randevu bilgileri güncelleme
        if (dto.AppointmentDate.HasValue) appointment.AppointmentDate = dto.AppointmentDate.Value;
        if (dto.AppointmentTime.HasValue) appointment.AppointmentTime = dto.AppointmentTime.Value;
        if (dto.Subject != null) appointment.Subject = dto.Subject;
        if (dto.RequestReason != null) appointment.RequestReason = dto.RequestReason;

        // Durum değişikliği (Hoca onay/red işlemi)
        if (dto.Status.HasValue)
        {
            var oldStatus = appointment.Status;
            appointment.Status = dto.Status.Value;
            appointment.ResponseDate = DateTime.Now;
            
            if (dto.Status.Value == AppointmentStatus.Rejected && !string.IsNullOrEmpty(dto.RejectionReason))
            {
                appointment.RejectionReason = dto.RejectionReason;
            }

            // Durum değişikliğinde bildirim gönder
            var notificationType = dto.Status.Value switch
            {
                AppointmentStatus.Approved => NotificationType.AppointmentConfirmed,
                AppointmentStatus.Rejected => NotificationType.AppointmentCancelled,
                AppointmentStatus.Cancelled => NotificationType.AppointmentCancelled,
                _ => NotificationType.General
            };

            var statusMessage = dto.Status.Value switch
            {
                AppointmentStatus.Approved => "onaylanmıştır",
                AppointmentStatus.Rejected => "reddedilmiştir",
                AppointmentStatus.Cancelled => "iptal edilmiştir",
                AppointmentStatus.Completed => "tamamlanmıştır",
                _ => "güncellenmiştir"
            };

            var rejectionInfo = dto.Status.Value == AppointmentStatus.Rejected && !string.IsNullOrEmpty(appointment.RejectionReason)
                ? $" Red nedeni: {appointment.RejectionReason}"
                : "";

            // Öğrenciye bildirim
            await _notificationService.CreateNotificationAsync(
                $"Randevu Talebi {statusMessage}",
                $"Sayın {appointment.StudentName}, {appointment.AppointmentDate:dd.MM.yyyy} tarihinde {appointment.AppointmentTime:hh\\:mm} saatindeki {appointment.TeacherName} hocasına olan randevu talebiniz {statusMessage}.{rejectionInfo}",
                notificationType,
                appointment.StudentEmail,
                appointment.Id
            );
        }

        appointment.UpdatedAt = DateTime.Now;

        return await Task.FromResult(appointment);
    }

    public async Task<bool> DeleteAppointmentAsync(int id)
    {
        var appointment = _appointments.FirstOrDefault(a => a.Id == id);
        if (appointment == null)
            return false;

        _appointments.Remove(appointment);
        return await Task.FromResult(true);
    }

    public async Task<List<Appointment>> GetAppointmentsByStudentEmailAsync(string email)
    {
        var appointments = _appointments
            .Where(a => a.StudentEmail.Equals(email, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(a => a.AppointmentDate)
            .ToList();

        return await Task.FromResult(appointments);
    }

    public async Task<List<Appointment>> GetAppointmentsByTeacherEmailAsync(string email)
    {
        var appointments = _appointments
            .Where(a => a.TeacherEmail.Equals(email, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(a => a.AppointmentDate)
            .ToList();

        return await Task.FromResult(appointments);
    }
}

