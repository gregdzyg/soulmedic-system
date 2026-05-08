using MediatR;
using SoulMedic.Api.Features.SpecialistServices.Queries.GetOffersByService;

namespace SoulMedic.Api.Features.SpecialistServices.Queries.GetOffersBySpecialist
{
    public class GetOffersBySpecialistQuery : IRequest<List<SpecialistServiceOfferDto>>
    {
        public int SpecialistId { get; set; }
    }
}
