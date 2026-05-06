using MediatR;

namespace SoulMedic.Api.Features.AppointmentNotes.Queries.GetAppointmentNotes
{
    public class GetAppointmentNotesQuery : IRequest<List<AppointmentNoteDto>>
    {
    }

    public class AppointmentNoteDto
    {
        public int Id { get; set; }
        public int AppointmentId { get; set; }
        public string Content { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}
