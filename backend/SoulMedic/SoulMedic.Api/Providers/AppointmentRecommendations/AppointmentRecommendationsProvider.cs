using Microsoft.EntityFrameworkCore;
using SoulMedic.Api.Data;
using SoulMedic.Api.Features.AppointmentRecommendations.Queries.GetAppointmentRecommendations;

namespace SoulMedic.Api.Providers.AppointmentRecommendations
{
    public class AppointmentRecommendationsProvider : IAppointmentRecommendationsProvider
    {
        private readonly ApplicationDbContext _context;

        public AppointmentRecommendationsProvider(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<AppointmentRecommendationDto>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _context.AppointmentRecommendations
                .AsNoTracking()
                .OrderByDescending(recommendation => recommendation.CreatedAt)
                .Select(recommendation => new AppointmentRecommendationDto
                {
                    Id = recommendation.Id,
                    AppointmentId = recommendation.AppointmentId,
                    Content = recommendation.Content,
                    CreatedAt = recommendation.CreatedAt
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<AppointmentRecommendationDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.AppointmentRecommendations
                .AsNoTracking()
                .Where(recommendation => recommendation.Id == id)
                .Select(recommendation => new AppointmentRecommendationDto
                {
                    Id = recommendation.Id,
                    AppointmentId = recommendation.AppointmentId,
                    Content = recommendation.Content,
                    CreatedAt = recommendation.CreatedAt
                })
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<AppointmentRecommendationDto?> GetByAppointmentIdAsync(int appointmentId, CancellationToken cancellationToken)
        {
            return await _context.AppointmentRecommendations
                .AsNoTracking()
                .Where(recommendation => recommendation.AppointmentId == appointmentId)
                .Select(recommendation => new AppointmentRecommendationDto
                {
                    Id = recommendation.Id,
                    AppointmentId = recommendation.AppointmentId,
                    Content = recommendation.Content,
                    CreatedAt = recommendation.CreatedAt
                })
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
