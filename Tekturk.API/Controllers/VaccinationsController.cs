using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tekturk.Business.Abstract;
using Tekturk.Domain.Dtos;
using Tekturk.Domain.Entities;

namespace Tekturk.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class VaccinationsController : ControllerBase
    {
      private readonly IVaccinationService _vaccinationService;
        public VaccinationsController(IVaccinationService vaccinationService)
        {
            _vaccinationService = vaccinationService;
        }
        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] VaccinationAddDto dto)
        {
            DateTime utcDate = DateTime.SpecifyKind(dto.AdministeredDate, DateTimeKind.Utc);

            var vaccination = new Vaccination
            {
                PatientId = dto.PatientId,
                DoctorId = dto.DoctorId,
                VaccineName = dto.VaccineName ?? "Bilinmiyor",
                DoseNumber = dto.DoseNumber ?? "-",
                AdministeredDate = utcDate
            };
            var result = await _vaccinationService.AddAsync(vaccination);   
            if(result.Success) return Ok(result);
            return BadRequest(result);
        }
    }
}
