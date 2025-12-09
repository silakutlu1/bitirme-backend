using ApiProject.Models.DTOs;
using ApiProject.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppointmentController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;
    private readonly ILogger<AppointmentController> _logger;

    public AppointmentController(IAppointmentService appointmentService, ILogger<AppointmentController> logger)
    {
        _appointmentService = appointmentService;
        _logger = logger;
    }

    /// <summary>
    /// Tüm randevuları getirir
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<Models.Appointment>>> GetAllAppointments()
    {
        try
        {
            var appointments = await _appointmentService.GetAllAppointmentsAsync();
            return Ok(appointments);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Randevular getirilirken hata oluştu");
            return StatusCode(500, "Randevular getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// ID'ye göre randevu getirir
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Models.Appointment>> GetAppointmentById(int id)
    {
        try
        {
            var appointment = await _appointmentService.GetAppointmentByIdAsync(id);
            if (appointment == null)
                return NotFound($"ID: {id} olan randevu bulunamadı");

            return Ok(appointment);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Randevu getirilirken hata oluştu");
            return StatusCode(500, "Randevu getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Öğrenci e-posta adresine göre randevuları getirir
    /// </summary>
    [HttpGet("student/{email}")]
    public async Task<ActionResult<List<Models.Appointment>>> GetAppointmentsByStudentEmail(string email)
    {
        try
        {
            var appointments = await _appointmentService.GetAppointmentsByStudentEmailAsync(email);
            return Ok(appointments);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Randevular getirilirken hata oluştu");
            return StatusCode(500, "Randevular getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Hoca e-posta adresine göre randevuları getirir
    /// </summary>
    [HttpGet("teacher/{email}")]
    public async Task<ActionResult<List<Models.Appointment>>> GetAppointmentsByTeacherEmail(string email)
    {
        try
        {
            var appointments = await _appointmentService.GetAppointmentsByTeacherEmailAsync(email);
            return Ok(appointments);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Randevular getirilirken hata oluştu");
            return StatusCode(500, "Randevular getirilirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Yeni randevu oluşturur
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Models.Appointment>> CreateAppointment([FromBody] AppointmentCreateDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var appointment = await _appointmentService.CreateAppointmentAsync(dto);
            return CreatedAtAction(nameof(GetAppointmentById), new { id = appointment.Id }, appointment);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Randevu oluşturulurken hata oluştu");
            return StatusCode(500, "Randevu oluşturulurken bir hata oluştu");
        }
    }

    /// <summary>
    /// Randevu günceller
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<Models.Appointment>> UpdateAppointment(int id, [FromBody] AppointmentUpdateDto dto)
    {
        try
        {
            var appointment = await _appointmentService.UpdateAppointmentAsync(id, dto);
            if (appointment == null)
                return NotFound($"ID: {id} olan randevu bulunamadı");

            return Ok(appointment);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Randevu güncellenirken hata oluştu");
            return StatusCode(500, "Randevu güncellenirken bir hata oluştu");
        }
    }

    /// <summary>
    /// Randevu siler
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAppointment(int id)
    {
        try
        {
            var result = await _appointmentService.DeleteAppointmentAsync(id);
            if (!result)
                return NotFound($"ID: {id} olan randevu bulunamadı");

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Randevu silinirken hata oluştu");
            return StatusCode(500, "Randevu silinirken bir hata oluştu");
        }
    }
}

