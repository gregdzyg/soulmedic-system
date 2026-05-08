using MediatR;
using SoulMedic.Api.Providers.SpecialistServices;

namespace SoulMedic.Api.Features.SpecialistServices.Queries.GetSpecialistServiceById
{
    public class GetSpecialistServiceByIdHandler : IRequestHandler<GetSpecialistServiceByIdQuery, SpecialistServiceDto?>
    {
        private readonly ISpecialistServicesProvider _specialistServicesProvider;

        public GetSpecialistServiceByIdHandler(ISpecialistServicesProvider specialistServicesProvider)
        {
            _specialistServicesProvider = specialistServicesProvider;
        }

        public async Task<SpecialistServiceDto?> Handle(GetSpecialistServiceByIdQuery request, CancellationToken cancellationToken)
        {
            var specialistService = await _specialistServicesProvider.GetByIdAsync(request.Id, cancellationToken);

            if (specialistService is null)
            {
                return null;
            }

            return new SpecialistServiceDto
            {
                Id = specialistService.Id,
                SpecialistId = specialistService.SpecialistId,
                SpecialistFullName = $"{specialistService.Specialist.FirstName} {specialistService.Specialist.LastName}",
                ServiceId = specialistService.ServiceId,
                ServiceName = specialistService.Service.Name,
                DurationInMinutes = specialistService.DurationInMinutes,
                Price = specialistService.Price
            };
        }
    }
}
