using MediatR;
using Microsoft.EntityFrameworkCore;
using SoulMedic.Api.Data;
using SoulMedic.Api.Domain.Entities;

namespace SoulMedic.Api.Features.AppointmentNotes.Commands.CreateAppointmentNote
{
    public class CreateAppointmentNoteHandler : IRequestHandler<CreateAppointmentNoteCommand, int>
    {
        private readonly ApplicationDbContext _context;

        public CreateAppointmentNoteHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(CreateAppointmentNoteCommand request, CancellationToken cancellationToken)
        {
            ValidateContent(request.Content);
            await EnsureAppointmentExistsAsync(request.AppointmentId, cancellationToken);
            await EnsureAppointmentNoteDoesNotExistAsync(request.AppointmentId, cancellationToken);

            var note = new AppointmentNote
            {
                AppointmentId = request.AppointmentId,
                Content = request.Content
            };

            _context.AppointmentNotes.Add(note);
            await _context.SaveChangesAsync(cancellationToken);

            return note.Id;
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

        private async Task EnsureAppointmentNoteDoesNotExistAsync(int appointmentId, CancellationToken cancellationToken)
        {
            var exists = await _context.AppointmentNotes
                .AnyAsync(note => note.AppointmentId == appointmentId, cancellationToken);

            if (exists)
            {
                throw new InvalidOperationException($"AppointmentNote for appointment with id: {appointmentId} already exists.");
            }
        }
    }
}
