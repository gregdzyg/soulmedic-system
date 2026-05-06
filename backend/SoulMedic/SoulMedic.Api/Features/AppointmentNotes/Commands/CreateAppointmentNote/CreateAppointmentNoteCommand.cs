using MediatR;

namespace SoulMedic.Api.Features.AppointmentNotes.Commands.CreateAppointmentNote
{
    public class CreateAppointmentNoteCommand : IRequest<int>
    {
        public int AppointmentId { get; set; }
        public string Content { get; set; } = null!;
    }
}
