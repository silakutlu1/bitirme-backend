using System.ComponentModel.DataAnnotations;
using ApiProject.Models;

namespace ApiProject.Models.DTOs;

public class AppointmentUpdateDto
{
    // Öğrenci Bilgileri (güncelleme için opsiyonel)
    public string? StudentName { get; set; }
    public string? StudentEmail { get; set; }
    public string? StudentPhone { get; set; }
    public string? StudentNumber { get; set; }

    // Hoca Bilgileri (güncelleme için opsiyonel)
    public string? TeacherName { get; set; }
    public string? TeacherEmail { get; set; }

    // Randevu Bilgileri
    public DateTime? AppointmentDate { get; set; }
    public TimeSpan? AppointmentTime { get; set; }
    public string? Subject { get; set; }
    public string? RequestReason { get; set; }

    // Durum ve Yanıt (Hoca için)
    public AppointmentStatus? Status { get; set; }
    public string? RejectionReason { get; set; } // Red nedeni (Status = Rejected ise)
}

