using System.ComponentModel.DataAnnotations;

namespace ApiProject.Models.DTOs;

public class AppointmentCreateDto
{
    // Öğrenci Bilgileri
    [Required(ErrorMessage = "Öğrenci adı gereklidir")]
    public string StudentName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Öğrenci e-posta adresi gereklidir")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz")]
    public string StudentEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "Öğrenci telefon numarası gereklidir")]
    public string StudentPhone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Öğrenci numarası gereklidir")]
    public string StudentNumber { get; set; } = string.Empty;

    // Hoca Bilgileri
    [Required(ErrorMessage = "Hoca adı gereklidir")]
    public string TeacherName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Hoca e-posta adresi gereklidir")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz")]
    public string TeacherEmail { get; set; } = string.Empty;

    // Randevu Bilgileri
    [Required(ErrorMessage = "Randevu tarihi gereklidir")]
    public DateTime AppointmentDate { get; set; }

    [Required(ErrorMessage = "Randevu saati gereklidir")]
    public TimeSpan AppointmentTime { get; set; }

    [Required(ErrorMessage = "Ders/Konu gereklidir")]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "Talep nedeni gereklidir")]
    public string RequestReason { get; set; } = string.Empty;
}

