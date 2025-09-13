using CCp.Data;
using CCp.DTOs;
using CCp.Models.Entities;
using CCp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CCp.Services.Implementations
{
    public class EventService : IEventService
    {
        private readonly AppDbContext _context;

        public EventService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Event> CreateEventAsync(CreateEventDTO dto)
        {
            var ev = new Event
            {
                Name = dto.Name,
                Venue = dto.Venue,
                EventDate = dto.EventDate,
                Description = dto.Description
            };
            _context.Events.Add(ev);
            await _context.SaveChangesAsync();
            return ev;
        }

        public async Task<bool> DeleteEventAsync(int id)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null) return false;
            _context.Events.Remove(ev);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Event>> GetAllEventsAsync()
        {
            return await _context.Events.ToListAsync();
        }

        public async Task<Event> GetEventByIdAsync(int id)
        {
            return await _context.Events.FindAsync(id);
        }

        public async Task<IEnumerable<Event>> SearchEventsAsync(string query)
        {
            return await _context.Events
                .Where(e => e.Name.Contains(query) || e.Venue.Contains(query))
                .ToListAsync();
        }

        public async Task<IEnumerable<Event>> FilterEventsAsync(string sortBy)
        {
            if (sortBy.ToLower() == "date")
                return await _context.Events.OrderBy(e => e.EventDate).ToListAsync();
            else if (sortBy.ToLower() == "venue")
                return await _context.Events.OrderBy(e => e.Venue).ToListAsync();
            else
                return await _context.Events.ToListAsync();
        }

        public async Task<Event> UpdateEventAsync(int id, UpdateEventDTO dto)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null) return null;
            ev.Name = dto.Name;
            ev.Venue = dto.Venue;
            ev.EventDate = dto.EventDate;
            ev.Description = dto.Description;
            await _context.SaveChangesAsync();
            return ev;
        }
    }
}
