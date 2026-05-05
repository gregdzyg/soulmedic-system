using Azure.Core;
using Microsoft.EntityFrameworkCore;
using SoulMedic.Api.Data;
using SoulMedic.Api.Domain.Entities;

namespace SoulMedic.Api.Providers.Rooms
{
    public class RoomsProvider : IRoomsProvider
    {
        private readonly ApplicationDbContext _context;
        public RoomsProvider(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Room>> GetAllAsync()
        {
            return await _context.Rooms
                .AsNoTracking()
                .Where(r => r.IsActive)
                .OrderBy(r => r.Floor)
                .ThenBy(r => r.Name)
                .ToListAsync();
        }

        public async Task<Room?> GetByIdAsync(int id)
        {
            return await _context.Rooms
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == id && r.IsActive);
        }
    }

}