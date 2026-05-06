using MediatR;
using SoulMedic.Api.Features.AppointmentNotes.Queries.GetAppointmentNotes;

namespace SoulMedic.Api.Features.AppointmentNotes.Queries.GetAppointmentNoteByAppointmentId
{
    public class GetAppointmentNoteByAppointmentIdQuery : IRequest<AppointmentNoteDto?>
    {
        public GetAppointmentNoteByAppointmentIdQuery(int appointmentId)
        {
            AppointmentId = appointmentId;
        }

        public int AppointmentId { get; set; }
    }
}
