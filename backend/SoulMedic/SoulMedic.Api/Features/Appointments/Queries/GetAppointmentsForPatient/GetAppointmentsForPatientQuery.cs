using MediatR;
using SoulMedic.Api.Features.Appointments.Queries.GetAppointments;

namespace SoulMedic.Api.Features.Appointments.Queries.GetAppointmentsForPatient
{
    public class GetAppointmentsForPatientQuery : IRequest<List<AppointmentListItemDto>>
    {
        public int PatientId { get; set; }
    }
}
