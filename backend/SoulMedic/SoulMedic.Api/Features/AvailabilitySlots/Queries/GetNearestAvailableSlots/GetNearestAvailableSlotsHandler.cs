using MediatR;
using SoulMedic.Api.Providers.AvailabilitySlots;

namespace SoulMedic.Api.Features.AvailabilitySlots.Queries.GetNearestAvailableSlots
{
    public class GetNearestAvailableSlotsHandler
        : IRequestHandler<GetNearestAvailableSlotsQuery, List<NearestAvailableSlotDto>>
    {
        private readonly IAvailabilitySlotsProvider _availabilitySlotsProvider;

        public GetNearestAvailableSlotsHandler(IAvailabilitySlotsProvider availabilitySlotsProvider)
        {
            _availabilitySlotsProvider = availabilitySlotsProvider;
        }

        public async Task<List<NearestAvailableSlotDto>> Handle(
            GetNearestAvailableSlotsQuery request,
            CancellationToken cancellationToken)
        {
            var limit = Math.Clamp(request.Limit, 1, 30);
            var slots = await _availabilitySlotsProvider
                .GetNearestAvailableSlotsAsync(limit, cancellationToken);

            return slots
                .SelectMany(slot => slot.Specialist.SpecialistServices
                    .Where(specialistService => specialistService.IsActive)
                    .Where(specialistService => specialistService.Service.IsActive)
                    .Where(specialistService =>
                        (slot.EndTime - slot.StartTime).TotalMinutes >= specialistService.DurationInMinutes)
                    .Select(specialistService => new NearestAvailableSlotDto
                    {
                        AvailabilitySlotId = slot.Id,
                        StartTime = slot.StartTime,
                        EndTime = slot.EndTime,
                        SpecialistServiceId = specialistService.Id,
                        SpecialistId = slot.SpecialistId,
                        SpecialistFullName = slot.Specialist.FirstName + " " + slot.Specialist.LastName,
                        SpecializationName = slot.Specialist.Specialization.Name,
                        ProfilePictureUrl = slot.Specialist.ProfilePictureUrl,
                        ServiceName = specialistService.Service.Name,
                        Price = specialistService.Price,
                        DurationMinutes = specialistService.DurationInMinutes
                    }))
                .OrderBy(slot => slot.StartTime)
                .Take(limit)
                .ToList();
        }
    }
}
