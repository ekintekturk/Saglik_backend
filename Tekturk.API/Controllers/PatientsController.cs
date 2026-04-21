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
    public class PatientsController : ControllerBase // sunucuyu boşa yormamak için controller yapmadık base yaptık
        // çünkü biz ön yüzü react ile çiziyoruz :D
    {
        private readonly IPatientService _patientService;
        private readonly IAuthService _authService;
        public PatientsController(IPatientService patientService,IAuthService authService)
        {
            _patientService = patientService;
            _authService = authService;
        }
        [HttpPost("register")]
        public async Task<IActionResult> RegisterPatient(PatientRegisterDto dto)
        {
            // e posta kontrol
            var userExists = await _authService.UserExists(dto.Email);
            if (!userExists.Success) return BadRequest(userExists);

            // user oluşturup rolü patient yapıyoruz
            var userDto = new UserForRegisterDto { Email = dto.Email,Password= dto.Password };
            var registerResult = await _authService.Register(userDto,Domain.Enums.UserRole.Patient);

            if (!registerResult.Success) return BadRequest(registerResult);

            // yeni userın id sini yakalıyoruz
            var newUserId = registerResult.Data.Id;

           
            // hasta profili oluşturuyoruz
            var patient = new Patient
            {
                UserId = newUserId,
                FullName = dto.FullName, // BURAYI DÜZELTTİK: Artık Dto'dan gelen FullName'i alıyor.
                IdentityNumber = dto.IdentityNumber,
                DateOfBirth = dto.DateOfBirth
            };
            var patientAddResult = await _patientService.AddAsync(patient);
            if(!patientAddResult.Success) return BadRequest(patientAddResult);

            return Ok(new Core.Utilities.Results.SuccessResult("Hasta kaydı başarıyla oluşturuldu!"));
        }

        [HttpGet("getdetailsbyid/{id}")]
        public async Task<IActionResult> GetDetailsById(Guid id)
        {
            // Business katmanında şu bilgileri Include ederek çeken bir metot yazdığını varsayıyoruz:
            // Patient + History + Appointments
            var result = await _patientService.GetPatientDetailsAsync(id);
            if (result.Success) return Ok(result);
            return BadRequest(result);
        }


        [HttpGet("getall")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _patientService.GetAllAsync();
            if(result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
        [HttpPost("add")]
        public async Task<IActionResult> Add(Patient patient)
        {
            var result =await _patientService.AddAsync(patient);
            if(result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpGet("getbyid")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _patientService.GetByIdAsync(id);
            if(result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);

        }
        [HttpPost("update")]
        public async Task<IActionResult> Update([FromBody] PatientUpdateDto dto)
        {
           var result = await _patientService.GetByIdAsync(dto.Id);
            if (!result.Success || result.Data == null) return BadRequest(new
            {
                success = false,
                message = "Hasta bulunamadı."
            });
            var originalPatient = result.Data;
            // sadece formdan gelen güvenli alanları değiştiriyoruz userid değişmez!!!!!!
            originalPatient.FullName = dto.FullName;
            originalPatient.IdentityNumber = dto.IdentityNumber;
            originalPatient.DateOfBirth = dto.DateOfBirth;

            // yeni haliyle sql e kaydediyoruz
            var updateResult = await _patientService.UpdateAsync(originalPatient);
            if (updateResult.Success) return Ok(new { success = true, message = "Başarıyla güncellendi" });
            return BadRequest(new {success =false,message="Güncelleme başarısız"});
        }

        [HttpPost("delete")]
        public async Task<IActionResult> Delete(Patient patient)
        {
            var result = await _patientService.DeleteAsync(patient);
            if (result.Success) return Ok(result);
            return BadRequest(result);  
            
        }

        [HttpGet("myprofile")]
        public async Task<IActionResult> GetMyProfile()
        {
            // tokendan useridyi çekiyoruz
            var userIdClaim = User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value
                ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if(string.IsNullOrEmpty(userIdClaim)) return Unauthorized(new { success = false, message = "Token'dan UserId okunamadı." });
            var currentUserId = Guid.Parse(userIdClaim);

            // tüm hastaları çekip useridsi bu hesaba ait olanı buluyoruz
            var allPatientsRes = await _patientService.GetAllAsync();
            if (!allPatientsRes.Success) return BadRequest(new { success = false, message = "Hastalar çekilemedi." });

            var myPatient = allPatientsRes.Data.FirstOrDefault(p => p.UserId == currentUserId);
            if (myPatient == null) return NotFound(new { success = false, message = "Bu hesaba ait hasta profili bulunamadı!" });

            // hastanın tam detaylarını dto olarak döndürüyoruz
            var detailResult = await _patientService.GetPatientDetailsAsync(myPatient.Id);
            if (detailResult.Success) return Ok(detailResult);
            return BadRequest(detailResult);
        }
    }
}
