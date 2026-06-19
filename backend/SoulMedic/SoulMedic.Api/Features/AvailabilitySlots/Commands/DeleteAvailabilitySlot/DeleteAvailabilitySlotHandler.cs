using MediatR;
using Microsoft.EntityFrameworkCore;
using SoulMedic.Api.Data;

namespace SoulMedic.Api.Features.AvailabilitySlots.Commands.DeleteAvailabilitySlot
{
    public class DeleteAvailabilitySlotHandler : IRequestHandler<DeleteAvailabilitySlotCommand>
    {
        private readonly ApplicationDbContext _context;

        public DeleteAvailabilitySlotHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task Handle(DeleteAvailabilitySlotCommand request, CancellationToken cancellationToken)
        {
            var availabilitySlot = await _context.AvailabilitySlots.FirstOrDefaultAsync(slot => slot.Id == request.Id && slot.IsActive, cancellationToken);

            if (availabilitySlot is null)
            {
                throw new KeyNotFoundException($"AvailabilitySlot with id: {request.Id} not found.");
            }

            if (!availabilitySlot.IsAvailable)
            {
                throw new InvalidOperationException("Reserved availability slots cannot be deleted.");
            }

            availabilitySlot.IsActive = false;
            availabilitySlot.IsAvailable = false;
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
