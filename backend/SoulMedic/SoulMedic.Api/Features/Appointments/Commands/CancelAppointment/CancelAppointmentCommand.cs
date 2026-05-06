using MediatR;

namespace SoulMedic.Api.Features.Appointments.Commands.CancelAppointment
{
    public class CancelAppointmentCommand : IRequest
    {
        public CancelAppointmentCommand(int id)
        {
            Id = id;
        }

        public int Id { get; set; }
    }
}
