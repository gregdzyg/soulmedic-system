using MediatR;
using SoulMedic.Api.Providers.AppointmentRecommendations;

namespace SoulMedic.Api.Features.AppointmentRecommendations.Queries.GetAppointmentRecommendations
{
    public class GetAppointmentRecommendationsHandler : IRequestHandler<GetAppointmentRecommendationsQuery, List<AppointmentRecommendationDto>>
    {
        private readonly IAppointmentRecommendationsProvider _provider;

        public GetAppointmentRecommendationsHandler(IAppointmentRecommendationsProvider provider)
        {
            _provider = provider;
        }

        public async Task<List<AppointmentRecommendationDto>> Handle(GetAppointmentRecommendationsQuery request, CancellationToken cancellationToken)
        {
            return await _provider.GetAllAsync(cancellationToken);
        }
    }
}
