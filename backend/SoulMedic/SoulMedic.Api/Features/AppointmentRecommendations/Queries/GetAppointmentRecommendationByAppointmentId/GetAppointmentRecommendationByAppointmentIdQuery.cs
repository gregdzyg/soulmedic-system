using MediatR;
using SoulMedic.Api.Features.AppointmentRecommendations.Queries.GetAppointmentRecommendations;

namespace SoulMedic.Api.Features.AppointmentRecommendations.Queries.GetAppointmentRecommendationByAppointmentId
{
    public class GetAppointmentRecommendationByAppointmentIdQuery : IRequest<AppointmentRecommendationDto?>
    {
        public GetAppointmentRecommendationByAppointmentIdQuery(int appointmentId)
        {
            AppointmentId = appointmentId;
        }

        public int AppointmentId { get; set; }
    }
}
