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
        public Task<List<SpecialistServiceOfferDto>> Handle(GetOffersByServiceQuery request, CancellationToken cancellationToken)
        {
            return _specialistServicesProvider.GetOffersByServiceIdAsync(request.ServiceId, cancellationToken);
        }
    }
}
