using MediatR;

namespace SoulMedic.Api.Features.AppointmentRecommendations.Commands.DeleteAppointmentRecommendation
{
    public class DeleteAppointmentRecommendationCommand : IRequest
    {
        public int Id { get; set; }
    }
}
