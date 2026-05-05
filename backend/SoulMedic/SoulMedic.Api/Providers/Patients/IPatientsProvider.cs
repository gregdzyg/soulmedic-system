using SoulMedic.Api.Domain.Entities;

namespace SoulMedic.Api.Providers.Patients
{
    public interface IPatientsProvider
    {
        Task<List<Patient>> GetAllAsync(CancellationToken cancellationToken);
        Task<Patient?> GetByIdAsync(int id, CancellationToken cancellationToken);
    }
}
