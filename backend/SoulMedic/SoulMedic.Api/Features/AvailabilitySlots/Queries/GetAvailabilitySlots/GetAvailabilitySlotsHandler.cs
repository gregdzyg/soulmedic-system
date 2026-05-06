using MediatR;
using SoulMedic.Api.Providers.AvailabilitySlots;

namespace SoulMedic.Api.Features.AvailabilitySlots.Queries.GetAvailabilitySlots
{
    public class GetAvailabilitySlotsHandler : IRequestHandler<GetAvailabilitySlotsQuery, List<AvailabilitySlotListItemDto>>
    {
        private readonly IAvailabilitySlotsProvider _provider;

        public GetAvailabilitySlotsHandler(IAvailabilitySlotsProvider provider)
        {
            _provider = provider;
        }

        public async Task<List<AvailabilitySlotListItemDto>> Handle(GetAvailabilitySlotsQuery request, CancellationToken cancellationToken)
        {
            var availabilitySlots = await _provider.GetAllAsync();

            var dtos = availabilitySlots.Select(slot => new AvailabilitySlotListItemDto
            {
                Id = slot.Id,
                SpecialistId = slot.SpecialistId,
                SpecialistFullName = $"{slot.Specialist.FirstName} {slot.Specialist.LastName}",
                StartTime = slot.StartTime,
                EndTime = slot.EndTime,
                IsAvailable = slot.IsAvailable
            }).ToList();

            return dtos;
        }
    }
}
