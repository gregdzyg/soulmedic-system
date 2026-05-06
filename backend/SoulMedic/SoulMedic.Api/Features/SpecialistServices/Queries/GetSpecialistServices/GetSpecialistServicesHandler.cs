using MediatR;
using SoulMedic.Api.Providers.SpecialistServices;

namespace SoulMedic.Api.Features.SpecialistServices.Queries.GetSpecialistServices
{
    public class GetSpecialistServicesHandler : IRequestHandler<GetSpecialistServicesQuery, List<SpecialistServiceListItemDto>>
    {
        private readonly ISpecialistServicesProvider _specialistServicesProvider;

        public GetSpecialistServicesHandler(ISpecialistServicesProvider specialistServicesProvider)
        {
            _specialistServicesProvider = specialistServicesProvider;
        }

        public async Task<List<SpecialistServiceListItemDto>> Handle(GetSpecialistServicesQuery request, CancellationToken cancellationToken)
        {
            var specialistServices = await _specialistServicesProvider.GetAllAsync();

            return specialistServices.Select(specialistService => new SpecialistServiceListItemDto
            {
                Id = specialistService.Id,
                SpecialistId = specialistService.SpecialistId,
                SpecialistFullName = $"{specialistService.Specialist.FirstName} {specialistService.Specialist.LastName}",
                ServiceId = specialistService.ServiceId,
                ServiceName = specialistService.Service.Name,
                DurationInMinutes = specialistService.DurationInMinutes,
                Price = specialistService.Price
            }).ToList();
        }
    }
}
