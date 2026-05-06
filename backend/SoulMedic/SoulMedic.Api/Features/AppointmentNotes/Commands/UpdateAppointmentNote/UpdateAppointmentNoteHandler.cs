using MediatR;
using Microsoft.EntityFrameworkCore;
using SoulMedic.Api.Data;

namespace SoulMedic.Api.Features.AppointmentNotes.Commands.UpdateAppointmentNote
{
    public class UpdateAppointmentNoteHandler : IRequestHandler<UpdateAppointmentNoteCommand>
    {
        private readonly ApplicationDbContext _context;

        public UpdateAppointmentNoteHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task Handle(UpdateAppointmentNoteCommand request, CancellationToken cancellationToken)
        {
            ValidateContent(request.Content);

            var note = await _context.AppointmentNotes
                .FirstOrDefaultAsync(appointmentNote => appointmentNote.Id == request.Id, cancellationToken);

            if (note is null)
            {
                throw new KeyNotFoundException($"AppointmentNote with id: {request.Id} not found.");
            }

            await EnsureAppointmentExistsAsync(request.AppointmentId, cancellationToken);
            await EnsureAppointmentNoteDoesNotExistAsync(request.Id, request.AppointmentId, cancellationToken);

            note.AppointmentId = request.AppointmentId;
            note.Content = request.Content;
            await _context.SaveChangesAsync(cancellationToken);
        }

        private static void ValidateContent(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                throw new ArgumentException("Content is required.");
            }
        }

        private async Task EnsureAppointmentExistsAsync(int appointmentId, CancellationToken cancellationToken)
        {
            var exists = await _context.Appointments
                .AnyAsync(appointment => appointment.Id == appointmentId, cancellationToken);

            if (!exists)
            {
                throw new KeyNotFoundException($"Appointment with id: {appointmentId} not found.");
            }
        }

        private async Task EnsureAppointmentNoteDoesNotExistAsync(int id, int appointmentId, CancellationToken cancellationToken)
        {
            var exists = await _context.AppointmentNotes
                .AnyAsync(note => note.Id != id && note.AppointmentId == appointmentId, cancellationToken);

            if (exists)
            {
                throw new InvalidOperationException($"AppointmentNote for appointment with id: {appointmentId} already exists.");
            }
        }
    }
}
