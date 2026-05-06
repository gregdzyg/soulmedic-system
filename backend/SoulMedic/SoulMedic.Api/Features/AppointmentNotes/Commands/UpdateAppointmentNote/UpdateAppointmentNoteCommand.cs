using MediatR;

namespace SoulMedic.Api.Features.AppointmentNotes.Commands.UpdateAppointmentNote
{
    public class UpdateAppointmentNoteCommand : IRequest
    {
        public int Id { get; set; }
        public int AppointmentId { get; set; }
        public string Content { get; set; } = null!;
    }
}
