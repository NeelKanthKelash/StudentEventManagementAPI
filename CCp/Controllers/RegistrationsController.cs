using CCp.DTOs;
using CCp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CCp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegistrationsController : ControllerBase
    {
        private readonly IRegistrationService _service;
        public RegistrationsController(IRegistrationService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegistrationDTO dto)
        {
            try
            {
                var reg = await _service.RegisterStudentAsync(dto);
                return Ok(reg);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
