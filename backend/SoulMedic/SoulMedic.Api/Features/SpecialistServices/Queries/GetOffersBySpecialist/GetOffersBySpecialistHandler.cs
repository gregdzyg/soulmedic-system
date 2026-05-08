using MediatR;
using SoulMedic.Api.Features.SpecialistServices.Queries.GetOffersByService;
using SoulMedic.Api.Providers.SpecialistServices;

namespace SoulMedic.Api.Features.SpecialistServices.Queries.GetOffersBySpecialist
{
    public class GetOffersBySpecialistHandler
        : IRequestHandler<GetOffersBySpecialistQuery, List<SpecialistServiceOfferDto>>
    {
        private readonly ISpecialistServicesProvider _specialistServicesProvider;

        public GetOffersBySpecialistHandler(ISpecialistServicesProvider specialistServicesProvider)
        {
            _specialistServicesProvider = specialistServicesProvider;
        }

        public async Task<List<SpecialistServiceOfferDto>> Handle(
            GetOffersBySpecialistQuery request,
            CancellationToken cancellationToken)
        {
            var offers = await _specialistServicesProvider
                .GetOffersBySpecialistIdAsync(request.SpecialistId, cancellationToken);

            return offers.Select(specialistService => new SpecialistServiceOfferDto
            {
                SpecialistServiceId = specialistService.Id,
                ServiceId = specialistService.ServiceId,
                ServiceName = specialistService.Service.Name,
                SpecialistId = specialistService.SpecialistId,
                SpecialistFullName = specialistService.Specialist.FirstName + " " + specialistService.Specialist.LastName,
                SpecializationName = specialistService.Specialist.Specialization.Name,
                ProfilePictureUrl = specialistService.Specialist.ProfilePictureUrl,
                SpecialistBio = specialistService.Specialist.Bio,
                Price = specialistService.Price,
                DurationMinutes = specialistService.DurationInMinutes
            }).ToList();
        }
    }
}
