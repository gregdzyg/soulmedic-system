using SoulMedic.Api.Domain.Entities;

namespace SoulMedic.Api.Providers.SpecialistServices
{
    public interface ISpecialistServicesProvider
    {
        Task<List<SpecialistService>> GetAllAsync();
        Task<SpecialistService?> GetByIdAsync(int id);
    }
}
