using MediatR;

namespace SoulMedic.Api.Features.AppointmentNotes.Commands.DeleteAppointmentNote
{
    public class DeleteAppointmentNoteCommand : IRequest
    {
        public int Id { get; set; }
    }
}
