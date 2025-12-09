namespace ApiProject.Models;

public class Appointment
{
    public int Id { get; set; }
    
    // Öğrenci Bilgileri
    public string StudentName { get; set; } = string.Empty;
    public string StudentEmail { get; set; } = string.Empty;
    public string StudentPhone { get; set; } = string.Empty;
    public string StudentNumber { get; set; } = string.Empty; // Öğrenci numarası
    
    // Hoca Bilgileri
    public string TeacherName { get; set; } = string.Empty;
    public string TeacherEmail { get; set; } = string.Empty;
    
    // Randevu Bilgileri
    public DateTime AppointmentDate { get; set; }
    public TimeSpan AppointmentTime { get; set; }
    public string Subject { get; set; } = string.Empty; // Ders/Konu
    public string RequestReason { get; set; } = string.Empty; // Talep nedeni/açıklama
    
    // Durum ve Tarih Bilgileri
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? ResponseDate { get; set; } // Hoca yanıt tarihi
    public string? RejectionReason { get; set; } // Red nedeni (varsa)
}

public enum AppointmentStatus
{
    Pending = 0,      // Beklemede (Hoca henüz yanıtlamadı)
    Approved = 1,     // Onaylandı
    Rejected = 2,     // Reddedildi
    Completed = 3,    // Tamamlandı
    Cancelled = 4     // İptal edildi
}

