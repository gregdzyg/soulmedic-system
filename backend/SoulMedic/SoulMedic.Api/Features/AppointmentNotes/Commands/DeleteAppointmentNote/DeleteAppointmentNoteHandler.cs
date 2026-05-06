using MediatR;
using Microsoft.EntityFrameworkCore;
using SoulMedic.Api.Data;

namespace SoulMedic.Api.Features.AppointmentNotes.Commands.DeleteAppointmentNote
{
    public class DeleteAppointmentNoteHandler : IRequestHandler<DeleteAppointmentNoteCommand>
    {
        private readonly ApplicationDbContext _context;

        public DeleteAppointmentNoteHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task Handle(DeleteAppointmentNoteCommand request, CancellationToken cancellationToken)
        {
            var note = await _context.AppointmentNotes
                .FirstOrDefaultAsync(appointmentNote => appointmentNote.Id == request.Id, cancellationToken);

            if (note is null)
            {
                throw new KeyNotFoundException($"AppointmentNote with id: {request.Id} not found.");
            }

            _context.AppointmentNotes.Remove(note);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
