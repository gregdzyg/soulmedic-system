using MediatR;
using SoulMedic.Api.Features.AppointmentRecommendations.Queries.GetAppointmentRecommendations;
using SoulMedic.Api.Providers.AppointmentRecommendations;

namespace SoulMedic.Api.Features.AppointmentRecommendations.Queries.GetAppointmentRecommendationById
{
    public class GetAppointmentRecommendationByIdHandler : IRequestHandler<GetAppointmentRecommendationByIdQuery, AppointmentRecommendationDto?>
    {
        private readonly IAppointmentRecommendationsProvider _provider;

        public GetAppointmentRecommendationByIdHandler(IAppointmentRecommendationsProvider provider)
        {
            _provider = provider;
        }

        public async Task<AppointmentRecommendationDto?> Handle(GetAppointmentRecommendationByIdQuery request, CancellationToken cancellationToken)
        {
            return await _provider.GetByIdAsync(request.Id, cancellationToken);
        }
    }
}
