using MediatR;

namespace SoulMedic.Api.Features.AvailabilitySlots.Queries.GetAvailabilitySlotById
{
    public class GetAvailabilitySlotByIdQuery : IRequest<AvailabilitySlotDto?>
    {
        public int Id { get; set; }

        public GetAvailabilitySlotByIdQuery(int id)
        {
            Id = id;
        }
    }

    public class AvailabilitySlotDto
    {
        public int Id { get; set; }
        public int SpecialistId { get; set; }
        public string SpecialistFullName { get; set; } = null!;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public bool IsAvailable { get; set; }
    }
}
