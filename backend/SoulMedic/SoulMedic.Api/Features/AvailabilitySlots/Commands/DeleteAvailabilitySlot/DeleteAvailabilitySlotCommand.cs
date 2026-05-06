using MediatR;

namespace SoulMedic.Api.Features.AvailabilitySlots.Commands.DeleteAvailabilitySlot
{
    public class DeleteAvailabilitySlotCommand : IRequest
    {
        public int Id { get; set; }
    }
}
