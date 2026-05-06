using MediatR;

namespace SoulMedic.Api.Features.AppointmentRecommendations.Queries.GetAppointmentRecommendations
{
    public class GetAppointmentRecommendationsQuery : IRequest<List<AppointmentRecommendationDto>>
    {
    }

    public class AppointmentRecommendationDto
    {
        public int Id { get; set; }
        public int AppointmentId { get; set; }
        public string Content { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}
