using SoulMedic.Api.Domain.Entities;

namespace SoulMedic.Api.Providers.AvailabilitySlots
{
    public interface IAvailabilitySlotsProvider
    {
        public Task<List<AvailabilitySlot>> GetAllAsync();
        public Task<AvailabilitySlot?> GetByIdAsync(int id);
        Task<List<AvailabilitySlot>> GetBySpecialistIdAsync(int specialistId, CancellationToken cancellationToken);
        Task<List<AvailabilitySlot>> GetAvailableSlotsBySpecialistIdAsync(int specialistId, CancellationToken cancellationToken);
        Task<List<AvailabilitySlot>> GetNearestAvailableSlotsAsync(int take, CancellationToken cancellationToken);
    }
}
