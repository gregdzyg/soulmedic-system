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

        public async Task<SpecialistService?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.SpecialistServices
                .AsNoTracking()
                .Include(specialistService => specialistService.Specialist)
                    .ThenInclude(specialist => specialist.Specialization)
                .Include(specialistService => specialistService.Service)
                .FirstOrDefaultAsync(specialistService => specialistService.Id == id && specialistService.IsActive, cancellationToken);
        }

        public async Task<List<SpecialistService>> GetOffersByServiceIdAsync(int serviceId, CancellationToken cancellationToken)
        {
            return await _context.SpecialistServices
                .AsNoTracking()
                .Where(specialistService => specialistService.ServiceId == serviceId)
                .Where(specialistService => specialistService.IsActive)
                .Where(specialistService => specialistService.Service.IsActive)
                .Where(specialistService => specialistService.Specialist.IsActive)
                .Include(specialistService => specialistService.Specialist)
                    .ThenInclude(specialist => specialist.Specialization)
                .Include(specialistService => specialistService.Service)
                .OrderBy(specialistService => specialistService.Specialist.LastName)
                .ThenBy(specialistService => specialistService.Specialist.FirstName)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<SpecialistService>> GetOffersBySpecialistIdAsync(int specialistId, CancellationToken cancellationToken)
        {
            return await _context.SpecialistServices
                .AsNoTracking()
                .Where(specialistService => specialistService.SpecialistId == specialistId)
                .Where(specialistService => specialistService.IsActive)
                .Where(specialistService => specialistService.Service.IsActive)
                .Where(specialistService => specialistService.Specialist.IsActive)
                .Include(specialistService => specialistService.Specialist)
                    .ThenInclude(specialist => specialist.Specialization)
                .Include(specialistService => specialistService.Service)
                .OrderBy(specialistService => specialistService.Service.Name)
                .ToListAsync(cancellationToken);
        }
    }
}
