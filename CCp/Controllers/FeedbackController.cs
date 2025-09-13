using CCp.DTOs;
using CCp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CCp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FeedbackController : ControllerBase
    {
        private readonly IFeedbackService _service;
        public FeedbackController(IFeedbackService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> SubmitFeedback(FeedbackDTO dto)
        {
            try
            {
                var feedback = await _service.SubmitFeedbackAsync(dto);
                return Ok(feedback);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
