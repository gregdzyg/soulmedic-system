using SoulMedic.Api.Domain.Entities;

namespace SoulMedic.Api.Providers.SpecialistServices
{
    public interface ISpecialistServicesProvider
    {
        Task<List<SpecialistService>> GetAllAsync();
        Task<SpecialistService?> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<List<SpecialistService>> GetOffersByServiceIdAsync(int serviceId, CancellationToken cancellationToken);
        Task<List<SpecialistService>> GetOffersBySpecialistIdAsync(int specialistId, CancellationToken cancellationToken);
    }
}
