using SoulMedic.Api.Domain.Entities;
using SoulMedic.Api.Features.SpecialistServices.Queries.GetOffersByService;

namespace SoulMedic.Api.Providers.SpecialistServices
{
    public interface ISpecialistServicesProvider
    {
        Task<List<SpecialistService>> GetAllAsync();
        Task<SpecialistService?> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<List<SpecialistServiceOfferDto>> GetOffersByServiceIdAsync(int serviceId, CancellationToken cancellationToken);
    }
}
