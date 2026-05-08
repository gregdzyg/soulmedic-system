using MediatR;

namespace SoulMedic.Api.Features.AvailabilitySlots.Queries.GetAvailableSlotsBySpecialistService
{
    public class GetAvailableSlotsBySpecialistServiceQuery : IRequest<List<AvailableSlotDto>>
    {
        public int SpecialistServiceId { get; set; }
    }

    public class AvailableSlotDto
    {
        public int AvailabilitySlotId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }
}
