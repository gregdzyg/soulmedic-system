using MediatR;
using SoulMedic.Api.Features.AppointmentRecommendations.Queries.GetAppointmentRecommendations;

namespace SoulMedic.Api.Features.AppointmentRecommendations.Queries.GetAppointmentRecommendationById
{
    public class GetAppointmentRecommendationByIdQuery : IRequest<AppointmentRecommendationDto?>
    {
        public GetAppointmentRecommendationByIdQuery(int id)
        {
            Id = id;
        }

        public int Id { get; set; }
    }
}
