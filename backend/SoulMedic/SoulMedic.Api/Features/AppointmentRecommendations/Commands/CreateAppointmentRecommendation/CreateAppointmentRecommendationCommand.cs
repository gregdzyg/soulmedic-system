using MediatR;

namespace SoulMedic.Api.Features.AppointmentRecommendations.Commands.CreateAppointmentRecommendation
{
    public class CreateAppointmentRecommendationCommand : IRequest<int>
    {
        public int AppointmentId { get; set; }
        public string Content { get; set; } = null!;
    }
}
