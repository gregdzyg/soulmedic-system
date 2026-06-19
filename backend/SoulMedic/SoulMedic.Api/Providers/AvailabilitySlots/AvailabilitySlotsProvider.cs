using Microsoft.EntityFrameworkCore;
using SoulMedic.Api.Data;
using SoulMedic.Api.Domain.Entities;

namespace SoulMedic.Api.Providers.AvailabilitySlots
{
    public class AvailabilitySlotsProvider : IAvailabilitySlotsProvider
    {
        private readonly ApplicationDbContext _context;

        public AvailabilitySlotsProvider(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<AvailabilitySlot>> GetAllAsync()
        {
            return await _context.AvailabilitySlots
                .AsNoTracking()
                .Where(slot => slot.IsActive)
                .Include(slot => slot.Specialist)
                .OrderBy(slot => slot.StartTime)
                .ToListAsync();
        }

        public async Task<List<AvailabilitySlot>> GetAvailableSlotsBySpecialistIdAsync(int specialistId, CancellationToken cancellationToken)
        {
            return await _context.AvailabilitySlots
                .AsNoTracking()
                .Where(slot => slot.SpecialistId == specialistId)
                .Where(slot => slot.IsAvailable)
                .Where(slot => slot.IsActive)
                .Where(slot => slot.StartTime > DateTime.UtcNow)
                .OrderBy(slot => slot.StartTime)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<AvailabilitySlot>> GetBySpecialistIdAsync(int specialistId, CancellationToken cancellationToken)
        {
            return await _context.AvailabilitySlots
                .AsNoTracking()
                .Where(slot => slot.SpecialistId == specialistId)
                .Where(slot => slot.IsActive)
                .OrderBy(slot => slot.StartTime)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<AvailabilitySlot>> GetNearestAvailableSlotsAsync(int take, CancellationToken cancellationToken)
        {
            return await _context.AvailabilitySlots
                .AsNoTracking()
                .Where(slot => slot.IsAvailable)
                .Where(slot => slot.IsActive)
                .Where(slot => slot.StartTime > DateTime.UtcNow)
                .Where(slot => slot.Specialist.IsActive)
                .Include(slot => slot.Specialist)
                    .ThenInclude(specialist => specialist.Specialization)
                .Include(slot => slot.Specialist)
                    .ThenInclude(specialist => specialist.SpecialistServices)
                    .ThenInclude(specialistService => specialistService.Service)
                .OrderBy(slot => slot.StartTime)
                .Take(take)
                .ToListAsync(cancellationToken);
        }

        public async Task<AvailabilitySlot?> GetByIdAsync(int id)
        {
            return await _context.AvailabilitySlots
                .AsNoTracking()
                .Include(slot => slot.Specialist)
                .FirstOrDefaultAsync(slot => slot.Id == id && slot.IsActive);
        }
    }
}
