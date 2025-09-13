
using CCp.Data;
using CCp.DTOs;
using CCp.Models.Entities;
using CCp.Services.Interfaces;

using Microsoft.EntityFrameworkCore;
namespace CCp.Services.Implementations
{
    public class RegistrationService : IRegistrationService
    {
        private readonly AppDbContext _context;

        public RegistrationService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Registration> RegisterStudentAsync(RegistrationDTO dto)
        {
            var exists = await _context.Registrations
                .AnyAsync(r => r.StudentId == dto.StudentId && r.EventId == dto.EventId);

            if (exists)
                throw new Exception("Student already registered for this event");

            var registration = new Registration
            {
                StudentId = dto.StudentId,
                EventId = dto.EventId,
                RegistrationDate = DateTime.Now
            };

            _context.Registrations.Add(registration);
            await _context.SaveChangesAsync();
            return registration;
        }
    }
}
