using MediatR;

namespace SoulMedic.Api.Features.AvailabilitySlots.Queries.GetNearestAvailableSlots
{
    public class GetNearestAvailableSlotsQuery : IRequest<List<NearestAvailableSlotDto>>
    {
        public int Limit { get; set; } = 30;
    }

    public class NearestAvailableSlotDto
    {
        public int AvailabilitySlotId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int SpecialistServiceId { get; set; }
        public int SpecialistId { get; set; }
        public string SpecialistFullName { get; set; } = string.Empty;
        public string SpecializationName { get; set; } = string.Empty;
        public string? ProfilePictureUrl { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int DurationMinutes { get; set; }
    }
}
