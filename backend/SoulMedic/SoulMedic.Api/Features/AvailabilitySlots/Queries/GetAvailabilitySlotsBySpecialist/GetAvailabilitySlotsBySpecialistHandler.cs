using MediatR;
using SoulMedic.Api.Providers.AvailabilitySlots;

namespace SoulMedic.Api.Features.AvailabilitySlots.Queries.GetAvailabilitySlotsBySpecialist
{
    public class GetAvailabilitySlotsBySpecialistHandler
        : IRequestHandler<GetAvailabilitySlotsBySpecialistQuery, List<SpecialistAvailabilitySlotDto>>
    {
        private readonly IAvailabilitySlotsProvider _provider;

        public GetAvailabilitySlotsBySpecialistHandler(IAvailabilitySlotsProvider provider)
        {
            _provider = provider;
        }

        public async Task<List<SpecialistAvailabilitySlotDto>> Handle(
            GetAvailabilitySlotsBySpecialistQuery request,
            CancellationToken cancellationToken)
        {
            var slots = await _provider.GetBySpecialistIdAsync(
                request.SpecialistId,
                cancellationToken);

            return slots.Select(slot => new SpecialistAvailabilitySlotDto
            {
                Id = slot.Id,
                SpecialistId = slot.SpecialistId,
                StartTime = slot.StartTime,
                EndTime = slot.EndTime,
                IsAvailable = slot.IsAvailable
            }).ToList();
        }
    }
}
