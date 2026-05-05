using SoulMedic.Api.Domain.Entities;

namespace SoulMedic.Api.Providers.Services
{
    public interface IServicesProvider
    {
        Task<List<Service>> GetAllAsync();
        Task<Service?> GetByIdAsync(int id);
    }
}
