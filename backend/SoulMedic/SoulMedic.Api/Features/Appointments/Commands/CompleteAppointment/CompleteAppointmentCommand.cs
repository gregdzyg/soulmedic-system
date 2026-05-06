using MediatR;

namespace SoulMedic.Api.Features.Appointments.Commands.CompleteAppointment
{
    public class CompleteAppointmentCommand : IRequest
    {
        public CompleteAppointmentCommand(int id)
        {
            Id = id;
        }

        public int Id { get; set; } 
    }
}
