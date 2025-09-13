using CCp.Data;
using CCp.DTOs;
using CCp.Models.Entities;
using CCp.Services.Interfaces;

namespace CCp.Services.Implementations
{
    public class FeedbackService : IFeedbackService
    {
        private readonly AppDbContext _context;

        public FeedbackService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Feedback> SubmitFeedbackAsync(FeedbackDTO dto)
        {
            var ev = await _context.Events.FindAsync(dto.EventId);
            if (ev == null)
                throw new Exception("Event not found");

            if (ev.EventDate > DateTime.Now)
                throw new Exception("Cannot submit feedback before event date");

            var feedback = new Feedback
            {
                StudentId = dto.StudentId,
                EventId = dto.EventId,
                Rating = dto.Rating,
                Comment = dto.Comment,
                SubmittedAt = DateTime.Now
            };

            _context.Feedbacks.Add(feedback);
            await _context.SaveChangesAsync();
            return feedback;
        }
    }
}
