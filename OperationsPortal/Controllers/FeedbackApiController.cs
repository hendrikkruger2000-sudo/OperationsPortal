using Microsoft.AspNetCore.Mvc;
using OperationsPortal.Models;
using Microsoft.EntityFrameworkCore;

namespace OperationsPortal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FeedbackApiController : ControllerBase
    {
        private readonly AppDbContext _context;
        public FeedbackApiController(AppDbContext context) => _context = context;

        // GET: /api/feedbackapi
        [HttpGet]
        public async Task<IActionResult> GetFeedbacks()
        {
            var feedbacks = await _context.Feedback.ToListAsync();
            return Ok(feedbacks);
        }

        // POST: /api/feedbackapi
        [HttpPost]
        public async Task<IActionResult> AddFeedback([FromBody] Feedback feedback)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Feedback.Add(feedback);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetFeedbacks), new { id = feedback.Id }, feedback);
        }
    }
}