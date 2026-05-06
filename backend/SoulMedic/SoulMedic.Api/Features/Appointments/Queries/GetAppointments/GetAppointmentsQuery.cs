using MediatR;
using SoulMedic.Api.Domain.Enums;

namespace SoulMedic.Api.Features.Appointments.Queries.GetAppointments
{
    public class GetAppointmentsQuery : IRequest<List<AppointmentListItemDto>>
    {
        public AppointmentStatus? Status { get; set; }
    }

    public class AppointmentListItemDto
    {
        public int Id { get; set; }

        public string PatientFullName { get; set; } = null!;

        public string SpecialistFullName { get; set; } = null!;

        public string ServiceName { get; set; } = null!;

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public AppointmentForm Form { get; set; }

        public AppointmentStatus? Status { get; set; }

        public string? RoomName { get; set; }
    }
}
