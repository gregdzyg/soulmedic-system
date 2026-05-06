using MediatR;
using SoulMedic.Api.Features.AppointmentNotes.Queries.GetAppointmentNotes;

namespace SoulMedic.Api.Features.AppointmentNotes.Queries.GetAppointmentNoteById
{
    public class GetAppointmentNoteByIdQuery : IRequest<AppointmentNoteDto?>
    {
        public GetAppointmentNoteByIdQuery(int id)
        {
            Id = id;
        }

        public int Id { get; set; }
    }
}
