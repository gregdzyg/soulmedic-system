using MediatR;

namespace SoulMedic.Api.Features.AvailabilitySlots.Queries.GetAvailabilitySlotsBySpecialist
{
    public class GetAvailabilitySlotsBySpecialistQuery : IRequest<List<SpecialistAvailabilitySlotDto>>
    {
        public int SpecialistId { get; set; }
    }

    public class SpecialistAvailabilitySlotDto
    {
        public int Id { get; set; }
        public int SpecialistId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public bool IsAvailable { get; set; }
    }
}
