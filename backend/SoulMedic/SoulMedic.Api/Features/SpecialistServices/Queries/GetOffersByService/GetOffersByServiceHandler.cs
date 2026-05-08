using MediatR;
using SoulMedic.Api.Providers.SpecialistServices;

namespace SoulMedic.Api.Features.SpecialistServices.Queries.GetOffersByService
{
    public class GetOffersByServiceHandler : IRequestHandler<GetOffersByServiceQuery, List<SpecialistServiceOfferDto>>
    {
        private readonly ISpecialistServicesProvider _specialistServicesProvider;
        public GetOffersByServiceHandler(ISpecialistServicesProvider specialistServicesProvider)
        {
            _specialistServicesProvider = specialistServicesProvider;
        }
        public async Task<List<SpecialistServiceOfferDto>> Handle(GetOffersByServiceQuery request, CancellationToken cancellationToken)
        {
            var offers = await _specialistServicesProvider.GetOffersByServiceIdAsync(request.ServiceId, cancellationToken);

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
