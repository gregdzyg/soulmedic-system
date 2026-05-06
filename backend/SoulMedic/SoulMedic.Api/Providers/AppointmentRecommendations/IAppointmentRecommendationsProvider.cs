using SoulMedic.Api.Features.AppointmentRecommendations.Queries.GetAppointmentRecommendations;

namespace SoulMedic.Api.Providers.AppointmentRecommendations
{
    public interface IAppointmentRecommendationsProvider
    {
        Task<List<AppointmentRecommendationDto>> GetAllAsync(CancellationToken cancellationToken);
        Task<AppointmentRecommendationDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<AppointmentRecommendationDto?> GetByAppointmentIdAsync(int appointmentId, CancellationToken cancellationToken);
    }
}
