using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tekturk.Business.Abstract;
using Tekturk.Domain.Dtos;
using Tekturk.Domain.Entities;
using Tekturk.Domain.Enums;

namespace Tekturk.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize] // Kilitli (Sadece biletli kullanıcılar/adminler girebilir)
public class DoctorsController : ControllerBase
{
    private readonly IDoctorService _doctorService;
    private readonly IAuthService _authService;

    // Dependency Injection: Sistemin bize DoctorManager'ı vermesini istiyoruz
    public DoctorsController(IDoctorService doctorService, IAuthService authService)
    {
        _doctorService = doctorService;
        _authService = authService;
    }
    // tek tuşla hem doktor hem hesap oluşturma kısmı
    [HttpPost("register")]
    public async Task<IActionResult> RegisterDoctor(DoctorRegisterDto dto)
    {
        // e posta daha önce alındı mı kontrolü
        var userExists = await _authService.UserExists(dto.Email);
        if (!userExists.Success) return BadRequest(userExists);

        //User (kurum hesabı) oluştur ve rolü Doctor belirliyoruz
        var userDto = new UserForRegisterDto { Email =dto.Email,Password = dto.Password };
        var registerResult = await _authService.Register(userDto, UserRole.Doctor);

        if (!registerResult.Success) return BadRequest(registerResult);

        // yeni oluşan hesabın idsini yakalıyoruz
        var newUserId = registerResult.Data.Id;

        // doktor tablosuna profili ekleyip idyi bağlama kısmı
        var doctor = new Doctor
        {
            UserId = newUserId,
            DepartmentId = dto.DepartmentId,
            Title = dto.Title,
            FullName = dto.FullName,
            Specialization = dto.Specialization
        };
        var doctorAddResult =await _doctorService.AddAsync(doctor);
        if(!doctorAddResult.Success) return BadRequest(doctorAddResult);
        return Ok(new Core.Utilities.Results.SuccessResult("Doktor hesabı ve profili başarıyla oluşturuldu!"));
    }



    [HttpGet("getall")]
    public async Task<IActionResult> GetAll()
    {
        var result = await _doctorService.GetAllAsync();
        if (result.Success) return Ok(result);
        return BadRequest(result);
    }

    [HttpGet("getbyid")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _doctorService.GetByIdAsync(id);
        if (result.Success) return Ok(result);
        return BadRequest(result);
    }

    [HttpPost("add")]
    public async Task<IActionResult> Add(Doctor doctor)
    {
        var result = await _doctorService.AddAsync(doctor);
        if (result.Success) return Ok(result);
        return BadRequest(result);
    }

    [HttpPost("update")] // Güncelleme Ucu
    public async Task<IActionResult> Update(Doctor doctor)
    {
        var result = await _doctorService.UpdateAsync(doctor);
        if (result.Success) return Ok(result);
        return BadRequest(result);
    }

    [HttpPost("delete")] // Silme Ucu
    public async Task<IActionResult> Delete(Doctor doctor)
    {
        var result = await _doctorService.DeleteAsync(doctor);
        if (result.Success) return Ok(result);
        return BadRequest(result);
    }
}