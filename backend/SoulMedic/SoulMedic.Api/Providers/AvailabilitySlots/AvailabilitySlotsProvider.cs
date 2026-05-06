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

        public async Task<AvailabilitySlot?> GetByIdAsync(int id)
        {
            return await _context.AvailabilitySlots
                .AsNoTracking()
                .Include(slot => slot.Specialist)
                .FirstOrDefaultAsync(slot => slot.Id == id && slot.IsActive);
        }
    }
}
