using MediatR;
using SoulMedic.Api.Providers.AvailabilitySlots;
using SoulMedic.Api.Providers.SpecialistServices;

namespace SoulMedic.Api.Features.AvailabilitySlots.Queries.GetAvailableSlotsBySpecialistService
{
    public class GetAvailableSlotsBySpecialistServiceHandler
        : IRequestHandler<GetAvailableSlotsBySpecialistServiceQuery, List<AvailableSlotDto>>
    {
        private readonly ISpecialistServicesProvider _specialistServicesProvider;
        private readonly IAvailabilitySlotsProvider _availabilitySlotsProvider;

        public GetAvailableSlotsBySpecialistServiceHandler(
            ISpecialistServicesProvider specialistServicesProvider,
            IAvailabilitySlotsProvider availabilitySlotsProvider)
        {
            _specialistServicesProvider = specialistServicesProvider;
            _availabilitySlotsProvider = availabilitySlotsProvider;
        }

        public async Task<List<AvailableSlotDto>> Handle(
            GetAvailableSlotsBySpecialistServiceQuery request,
            CancellationToken cancellationToken)
        {
            var specialistService = await _specialistServicesProvider
                .GetByIdAsync(request.SpecialistServiceId, cancellationToken);

            if (specialistService is null)
            {
                return new List<AvailableSlotDto>();
            }

            var slots = await _availabilitySlotsProvider
                .GetAvailableSlotsBySpecialistIdAsync(
                    specialistService.SpecialistId,
                    cancellationToken);

            var requiredDuration = specialistService.DurationInMinutes;

            var matchingSlots = slots
                .Where(slot => (slot.EndTime - slot.StartTime).TotalMinutes >= requiredDuration)
                .ToList();

            return matchingSlots.Select(slot => new AvailableSlotDto
            {
                AvailabilitySlotId = slot.Id,
                StartTime = slot.StartTime,
                EndTime = slot.EndTime
            }).ToList();
        }
    }
}