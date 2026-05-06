using MediatR;
using Microsoft.EntityFrameworkCore;
using SoulMedic.Api.Data;
using SoulMedic.Api.Domain.Enums;

namespace SoulMedic.Api.Features.Appointments.Commands.CompleteAppointment
{
    public class CompleteAppointmentHandler : IRequestHandler<CompleteAppointmentCommand>
    {
        private readonly ApplicationDbContext _context;
        public CompleteAppointmentHandler(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task Handle(CompleteAppointmentCommand request, CancellationToken cancellationToken)
        {
            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(appointment => appointment.Id == request.Id, cancellationToken);

            if (appointment is null)
            {
                throw new KeyNotFoundException($"Appointment with id: {request.Id} not found.");
            }

            if (appointment.Status != AppointmentStatus.Scheduled)
            {
                throw new InvalidOperationException(
                    $"Only appointments with status: {AppointmentStatus.Scheduled} can be completed.");
            }

            appointment.Status = AppointmentStatus.Completed;

            await _context.SaveChangesAsync(cancellationToken);
        }

    }
}
