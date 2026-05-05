using Microsoft.EntityFrameworkCore;
using SoulMedic.Api.Data;
using SoulMedic.Api.Domain.Entities;

namespace SoulMedic.Api.Providers.Patients
{
    public class PatientsProvider : IPatientsProvider
    {
        private readonly ApplicationDbContext _context;

        public PatientsProvider(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Patient>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _context.Patients
                .AsNoTracking()
                .Where(p => p.IsActive)
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
                .ToListAsync(cancellationToken);
        }

        public async Task<Patient?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.Patients
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id && p.IsActive, cancellationToken);
        }
    }
}
