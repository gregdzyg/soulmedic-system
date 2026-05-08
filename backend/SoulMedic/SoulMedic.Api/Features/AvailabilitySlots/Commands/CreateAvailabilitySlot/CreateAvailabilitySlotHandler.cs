using MediatR;
using SoulMedic.Api.Data;
using SoulMedic.Api.Domain.Entities;

namespace SoulMedic.Api.Features.AvailabilitySlots.Commands.CreateAvailabilitySlot
{
    public class CreateAvailabilitySlotHandler : IRequestHandler<CreateAvailabilitySlotCommand, int>
    {
        private readonly ApplicationDbContext _context;

        public CreateAvailabilitySlotHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(CreateAvailabilitySlotCommand request, CancellationToken cancellationToken)
        {
            var availabilitySlot = new AvailabilitySlot
            {
                SpecialistId = request.SpecialistId,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                IsAvailable = request.IsAvailable,
                IsActive = true
            };

            _context.AvailabilitySlots.Add(availabilitySlot);
            await _context.SaveChangesAsync(cancellationToken);

            return availabilitySlot.Id;
        }
    }
}
