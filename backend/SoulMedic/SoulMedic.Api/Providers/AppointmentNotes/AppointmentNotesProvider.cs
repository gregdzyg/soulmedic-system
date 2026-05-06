using Microsoft.EntityFrameworkCore;
using SoulMedic.Api.Data;
using SoulMedic.Api.Features.AppointmentNotes.Queries.GetAppointmentNotes;

namespace SoulMedic.Api.Providers.AppointmentNotes
{
    public class AppointmentNotesProvider : IAppointmentNotesProvider
    {
        private readonly ApplicationDbContext _context;

        public AppointmentNotesProvider(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<AppointmentNoteDto>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _context.AppointmentNotes
                .AsNoTracking()
                .OrderByDescending(note => note.CreatedAt)
                .Select(note => new AppointmentNoteDto
                {
                    Id = note.Id,
                    AppointmentId = note.AppointmentId,
                    Content = note.Content,
                    CreatedAt = note.CreatedAt
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<AppointmentNoteDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.AppointmentNotes
                .AsNoTracking()
                .Where(note => note.Id == id)
                .Select(note => new AppointmentNoteDto
                {
                    Id = note.Id,
                    AppointmentId = note.AppointmentId,
                    Content = note.Content,
                    CreatedAt = note.CreatedAt
                })
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<AppointmentNoteDto?> GetByAppointmentIdAsync(int appointmentId, CancellationToken cancellationToken)
        {
            return await _context.AppointmentNotes
                .AsNoTracking()
                .Where(note => note.AppointmentId == appointmentId)
                .Select(note => new AppointmentNoteDto
                {
                    Id = note.Id,
                    AppointmentId = note.AppointmentId,
                    Content = note.Content,
                    CreatedAt = note.CreatedAt
                })
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
