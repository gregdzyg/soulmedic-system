using MediatR;
using Microsoft.EntityFrameworkCore;
using SoulMedic.Api.Data;
using SoulMedic.Api.Domain.Enums;

namespace SoulMedic.Api.Features.Appointments.Commands.CancelAppointment
{
    public class CancelAppointmentHandler : IRequestHandler<CancelAppointmentCommand>
    {
        private readonly ApplicationDbContext _context;
        public CancelAppointmentHandler(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task Handle(CancelAppointmentCommand request, CancellationToken cancellationToken)
        {
            var appointment = await _context.Appointments
                .Include(appointment => appointment.AvailabilitySlot)
                .FirstOrDefaultAsync(appointment => appointment.Id == request.Id, cancellationToken);

            if(appointment == null)
            {
                throw new KeyNotFoundException($"Appointment with id: {request.Id} not found.");
            }

            if(appointment.Status != AppointmentStatus.Scheduled) 
            {
                throw new InvalidOperationException($"Only appointments with status: {AppointmentStatus.Scheduled} can be cancelled.");
            }

            if (!appointment.AvailabilitySlot.IsActive)
            {
                throw new InvalidOperationException("Cannot release inactive availability slot.");
            }

            appointment.Status = AppointmentStatus.Cancelled;
            appointment.AvailabilitySlot.IsAvailable = true;
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
