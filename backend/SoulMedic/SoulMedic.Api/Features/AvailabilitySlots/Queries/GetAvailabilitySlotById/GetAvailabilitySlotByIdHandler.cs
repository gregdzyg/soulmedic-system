using MediatR;
using SoulMedic.Api.Providers.AvailabilitySlots;

namespace SoulMedic.Api.Features.AvailabilitySlots.Queries.GetAvailabilitySlotById
{
    public class GetAvailabilitySlotByIdHandler : IRequestHandler<GetAvailabilitySlotByIdQuery, AvailabilitySlotDto?>
    {
        private readonly IAvailabilitySlotsProvider _provider;

        public GetAvailabilitySlotByIdHandler(IAvailabilitySlotsProvider provider)
        {
            _provider = provider;
        }

        public async Task<AvailabilitySlotDto?> Handle(GetAvailabilitySlotByIdQuery request, CancellationToken cancellationToken)
        {
            var availabilitySlot = await _provider.GetByIdAsync(request.Id);

            if (availabilitySlot is null)
                return null;

            return new AvailabilitySlotDto
            {
                Id = availabilitySlot.Id,
                SpecialistId = availabilitySlot.SpecialistId,
                SpecialistFullName = $"{availabilitySlot.Specialist.FirstName} {availabilitySlot.Specialist.LastName}",
                StartTime = availabilitySlot.StartTime,
                EndTime = availabilitySlot.EndTime,
                IsAvailable = availabilitySlot.IsAvailable
            };
        }
    }
}
