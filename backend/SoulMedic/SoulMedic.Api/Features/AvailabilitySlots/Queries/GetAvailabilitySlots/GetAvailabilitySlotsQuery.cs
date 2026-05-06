using MediatR;

namespace SoulMedic.Api.Features.AvailabilitySlots.Queries.GetAvailabilitySlots
{
    public class GetAvailabilitySlotsQuery : IRequest<List<AvailabilitySlotListItemDto>>
    {
    }

    public class AvailabilitySlotListItemDto
    {
        public int Id { get; set; }
        public int SpecialistId { get; set; }
        public string SpecialistFullName { get; set; } = null!;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public bool IsAvailable { get; set; }
    }
}
