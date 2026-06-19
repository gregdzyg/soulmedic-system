using MediatR;
using Microsoft.EntityFrameworkCore;
using SoulMedic.Api.Data;

namespace SoulMedic.Api.Features.AvailabilitySlots.Commands.UpdateAvailabilitySlot
{
    public class UpdateAvailabilitySlotHandler : IRequestHandler<UpdateAvailabilitySlotCommand>
    {
        private readonly ApplicationDbContext _context;

        public UpdateAvailabilitySlotHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task Handle(UpdateAvailabilitySlotCommand request, CancellationToken cancellationToken)
        {
            var availabilitySlot = await _context.AvailabilitySlots.FirstOrDefaultAsync(
                slot => slot.Id == request.Id && slot.IsActive,
                cancellationToken);

            if (availabilitySlot is null)
            {
                throw new KeyNotFoundException($"AvailabilitySlot with id: {request.Id} not found.");
            }

            if (!availabilitySlot.IsAvailable)
            {
                throw new InvalidOperationException("Reserved availability slots cannot be updated.");
            }

            availabilitySlot.SpecialistId = request.SpecialistId;
            availabilitySlot.StartTime = request.StartTime;
            availabilitySlot.EndTime = request.EndTime;
            availabilitySlot.IsAvailable = request.IsAvailable;

            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
