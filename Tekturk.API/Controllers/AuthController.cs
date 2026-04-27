using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Tekturk.Business.Abstract;
using Tekturk.Domain.Dtos;

namespace Tekturk.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        //dependency injection  controllera sen authmanageri kullanacaksın diyoruz
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login(UserForLoginDto userForLoginDto)
        {
            // manager a gidip giriş yapmayı deniyoruz
            var userToLogin = await _authService.Login(userForLoginDto);

            if(!userToLogin.Success)
            {
                return BadRequest(userToLogin); // fronta bulunamadı mesajı
            }
            return Ok(userToLogin);
        }

        [HttpPost("register")]
        public async Task<IActionResult>Register(UserForRegisterDto userForRegisterDto)
        {
            var userExists = await _authService.UserExists(userForRegisterDto.Email);
            if(!userExists.Success)
            {
                return BadRequest(userExists);
            }
            var registerResult = await _authService.Register(userForRegisterDto);
            
            if(registerResult.Success)
            {
                return Ok(registerResult); //Kullanıcı başarıyla kaydedildi döner

            }

            return BadRequest(registerResult);
        }
        [HttpPost("updateprofile")]
        [Authorize] // Sadece token ile giriş yapmış olanlar bu uca erişebilir!
        public async Task<IActionResult> UpdateProfile(UpdateProfileDto updateProfileDto)
        {
            // O an giriş yapmış olan kişinin Token'ı içinden e-postasını cımbızla
            var currentUserEmail = User.FindFirst(ClaimTypes.Email)?.Value;

            if (string.IsNullOrEmpty(currentUserEmail))
            {
                return Unauthorized(new { Success = false, Message = "Oturum süreniz dolmuş veya geçersiz." });
            }

            // İşlemi Manager'a pasla
            var updateResult = await _authService.UpdateProfile(currentUserEmail, updateProfileDto);

            if (!updateResult.Success)
            {
                return BadRequest(updateResult); // Eski şifre yanlışsa buraya düşer
            }

            return Ok(updateResult); // Başarılıysa React'a yeşil ışık yak!
        }


    }
}
