using CCp.DTOs;
using CCp.Models.Entities;

namespace CCp.Services.Interfaces
{
    public interface IFeedbackService
    {
        Task<Feedback> SubmitFeedbackAsync(FeedbackDTO dto);
    }
}
