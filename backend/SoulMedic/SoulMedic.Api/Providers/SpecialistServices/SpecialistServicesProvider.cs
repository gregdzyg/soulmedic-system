using Microsoft.EntityFrameworkCore;
using SoulMedic.Api.Data;
using SoulMedic.Api.Domain.Entities;
using SoulMedic.Api.Features.SpecialistServices.Queries.GetOffersByService;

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
                .Include(specialistService => specialistService.Service)
                .FirstOrDefaultAsync(specialistService => specialistService.Id == id && specialistService.IsActive);
        }

        public async Task<List<SpecialistServiceOfferDto>> GetOffersByServiceIdAsync(int serviceId, CancellationToken cancellationToken)
        {
            return await _context.SpecialistServices
                .AsNoTracking()
                .Where(ss => ss.ServiceId == serviceId)
                .Where(ss => ss.Service.IsActive)
                .Where(ss => ss.Specialist.IsActive)
                .OrderBy(ss => ss.Specialist.LastName)
                .ThenBy(ss => ss.Specialist.FirstName)
                .Select(ss => new SpecialistServiceOfferDto
                {
                    SpecialistServiceId = ss.Id,

                    ServiceId = ss.ServiceId,
                    ServiceName = ss.Service.Name,

                    SpecialistId = ss.SpecialistId,
                    SpecialistFullName = ss.Specialist.FirstName + " " + ss.Specialist.LastName,
                    SpecializationName = ss.Specialist.Specialization.Name,
                    ProfilePictureUrl = ss.Specialist.ProfilePictureUrl,
                    SpecialistBio = ss.Specialist.Bio,
                    Price = ss.Price,
                    DurationMinutes = ss.DurationInMinutes
                })
                .ToListAsync(cancellationToken);
        }

      
    }
}
