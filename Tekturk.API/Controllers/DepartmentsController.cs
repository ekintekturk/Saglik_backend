using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tekturk.Business.Abstract;
using Tekturk.Infrastructure.Contexts;
using Tekturk.Domain.Entities;
namespace Tekturk.API.Controllers

{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DepartmentsController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentsController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }
        [HttpGet("getall")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _departmentService.GetAllActiveDepartmentAsync();

            if(result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
        [HttpPost("add")]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> Add([FromBody]Department department)
        {
            // ID'yi otomatik oluşturması için (eğer veritabanı kendi atamıyorsa)
            department.Id = Guid.NewGuid();

            var result = await _departmentService.AddAsync(department);
            if (result.Success) return Ok(result);
            return BadRequest(result);
        }
    }
}
