using SoulMedic.Api.Domain.Entities;

namespace SoulMedic.Api.Providers.Rooms
{
    public interface IRoomsProvider
    {
       public Task<List<Room>> GetAllAsync();
       public Task<Room?> GetByIdAsync(int id);
    }
}
