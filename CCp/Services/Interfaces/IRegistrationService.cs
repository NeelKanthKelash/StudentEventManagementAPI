using CCp.DTOs;
using CCp.Models.Entities;

namespace CCp.Services.Interfaces
{
    public interface IRegistrationService
    {
        Task<Registration> RegisterStudentAsync(RegistrationDTO dto);
    }
}
