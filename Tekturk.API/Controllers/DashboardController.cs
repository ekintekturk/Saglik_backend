using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tekturk.Domain.Dtos;
using Tekturk.Infrastructure.Contexts;

namespace Tekturk.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] 
    public class DashboardController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("getstats")]
       public async Task<IActionResult>GetStats()
        {
            // zaman hesaplamalarında postgre hata vermesin diye utc kullanıyoruz
            var today = DateTime.Now.Date;
            var tomorrow = today.AddDays(1);
            var eighteenYearsAgo = today.AddYears(-18);
            var sixtyFiveYearsAgo = today.AddYears(-65);

            var stats = new DashboardStatsDto
            {
                TotalPatients = await _context.Patients.CountAsync(),

                // doğum tarihi 18 yıl önceden yakın olanlar  2015 doğumlular
                PediatricPatients = await _context.Patients.CountAsync(p => p.DateOfBirth > eighteenYearsAgo),

                // doğum tarihi 65 yıl önceden daha uzak olanlar 1950 doğumlular
                SeniorPatients = await _context.Patients.CountAsync(p => p.DateOfBirth <= sixtyFiveYearsAgo),
                // sadece bugünün randevuları
                TodayAppointments = await _context.Appointments
                .CountAsync(a => a.AppointmentDate >= today && a.AppointmentDate < tomorrow),
                // Durumu aktif olan tüm randevular
                ActiveAppointments = await _context.Appointments.CountAsync(a => a.Status == "Active"),

                // yazılan  toplam reçete sayııs
                TotalPrescriptions = await _context.Prescriptions.CountAsync()
            };
            return Ok(new {success =true,data = stats});
        }
        
    }
}
