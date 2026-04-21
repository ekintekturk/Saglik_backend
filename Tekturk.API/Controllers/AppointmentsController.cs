using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tekturk.Business.Abstract;
using Tekturk.Domain.Dtos;
using Tekturk.Domain.Entities;
using Tekturk.Infrastructure.Contexts;

namespace Tekturk.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;
        private readonly ApplicationDbContext _context;
        public AppointmentsController(IAppointmentService appointmentService, ApplicationDbContext context)
        {
            _appointmentService = appointmentService;
            _context = context;

        }
        [HttpGet("getall")]
        public async Task<IActionResult> GetAll()
        {
            var result =await _appointmentService.GetAllAsync();
            if (result.Success) return Ok(result);
            return BadRequest(result);
        }
        [HttpGet("getbyid")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _appointmentService.GetByIdAsync(id);
            if (result.Success) return Ok(result);
            return BadRequest(result);

        }

        [HttpPost("add")]
        public async Task<IActionResult> AddAsync([FromBody] AppointmentAddDto dto)
        {
            var realPatient = _context.Patients.FirstOrDefault(p => p.UserId == dto.PatientId);
            if (realPatient == null)
            {
                return BadRequest(new { success = false, message = "Sistemde hasta kaydınız bulunamadı!" });
            }
            DateTime utcDate = DateTime.SpecifyKind(dto.AppointmentDate, DateTimeKind.Utc);

            var appointment = new Appointment
            {
                PatientId = realPatient.Id, // Gerçek hasta idsini verdik
                DoctorId = dto.DoctorId,
                AppointmentDate = utcDate,
                Notes = dto.Notes ?? "",
                Status = "Active"
            };
            var result = await _appointmentService.AddAsync(appointment);

            if (result.Success) return Ok(result);
            return BadRequest(result);
        }

        [HttpPost("update")]
        public async Task<IActionResult> Update(Appointment appointment)
        {
            var result = await _appointmentService.UpdateAsync(appointment);
            if (result.Success) return Ok(result);
            return BadRequest(result);
        }
        [HttpPost("Delete")]
        public async Task<IActionResult> Delete(Appointment appointment)
        {
            var result = await _appointmentService.DeleteAsync(appointment);
            if (result.Success) return Ok(result);
            return BadRequest(result);
        }
    }
}
