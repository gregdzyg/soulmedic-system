using MediatR;

namespace SoulMedic.Api.Features.AppointmentRecommendations.Commands.UpdateAppointmentRecommendation
{
    public class UpdateAppointmentRecommendationCommand : IRequest
    {
        public int Id { get; set; }
        public int AppointmentId { get; set; }
        public string Content { get; set; } = null!;
    }
}
