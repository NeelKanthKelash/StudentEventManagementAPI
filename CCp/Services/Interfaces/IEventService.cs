using CCp.DTOs;
using CCp.Models.Entities;

namespace CCp.Services.Interfaces
{
    public interface IEventService
    {
        Task<IEnumerable<Event>> GetAllEventsAsync();
        Task<Event> GetEventByIdAsync(int id);
        Task<Event> CreateEventAsync(CreateEventDTO dto);
        Task<Event> UpdateEventAsync(int id, UpdateEventDTO dto);
        Task<bool> DeleteEventAsync(int id);
        Task<IEnumerable<Event>> SearchEventsAsync(string query);
        Task<IEnumerable<Event>> FilterEventsAsync(string sortBy);
    }
}
