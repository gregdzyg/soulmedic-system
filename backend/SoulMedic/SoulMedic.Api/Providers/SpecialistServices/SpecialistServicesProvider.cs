using Microsoft.EntityFrameworkCore;
using SoulMedic.Api.Data;
using SoulMedic.Api.Domain.Entities;

namespace SoulMedic.Api.Providers.SpecialistServices
{
    public class SpecialistServicesProvider : ISpecialistServicesProvider
    {
        private readonly ApplicationDbContext _context;

        public SpecialistServicesProvider(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<SpecialistService>> GetAllAsync()
        {
            return await _context.SpecialistServices
                .AsNoTracking()
                .Where(specialistService => specialistService.IsActive && specialistService.Specialist.IsActive && specialistService.Service.IsActive)
                .Include(specialistService => specialistService.Specialist)
                .Include(specialistService => specialistService.Service)
                .OrderBy(specialistService => specialistService.Specialist.LastName)
                .ThenBy(specialistService => specialistService.Service.Name)
                .ToListAsync();
        }

        public async Task<SpecialistService?> GetByIdAsync(int id)
        {
            return await _context.SpecialistServices
                .AsNoTracking()
                .Include(specialistService => specialistService.Specialist)
                .Include(specialistService => specialistService.Service)
                .FirstOrDefaultAsync(specialistService => specialistService.Id == id && specialistService.IsActive);
        }
    }
}
