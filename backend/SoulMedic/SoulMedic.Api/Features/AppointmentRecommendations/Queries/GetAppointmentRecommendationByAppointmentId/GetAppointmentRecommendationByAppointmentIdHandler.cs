using MediatR;
using SoulMedic.Api.Features.AppointmentRecommendations.Queries.GetAppointmentRecommendations;
using SoulMedic.Api.Providers.AppointmentRecommendations;

namespace SoulMedic.Api.Features.AppointmentRecommendations.Queries.GetAppointmentRecommendationByAppointmentId
{
    public class GetAppointmentRecommendationByAppointmentIdHandler : IRequestHandler<GetAppointmentRecommendationByAppointmentIdQuery, AppointmentRecommendationDto?>
    {
        private readonly IAppointmentRecommendationsProvider _provider;

        public GetAppointmentRecommendationByAppointmentIdHandler(IAppointmentRecommendationsProvider provider)
        {
            _provider = provider;
        }

        public async Task<AppointmentRecommendationDto?> Handle(GetAppointmentRecommendationByAppointmentIdQuery request, CancellationToken cancellationToken)
        {
            return await _provider.GetByAppointmentIdAsync(request.AppointmentId, cancellationToken);
        }
    }
}
