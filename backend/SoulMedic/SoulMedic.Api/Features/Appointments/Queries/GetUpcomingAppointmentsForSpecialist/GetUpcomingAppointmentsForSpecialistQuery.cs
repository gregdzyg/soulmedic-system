using MediatR;
using SoulMedic.Api.Domain.Enums;

namespace SoulMedic.Api.Features.Appointments.Queries.GetUpcomingAppointmentsForSpecialist
{
    public class GetUpcomingAppointmentsForSpecialistQuery
        : IRequest<List<SpecialistUpcomingAppointmentDto>>
    {
        public int SpecialistId { get; set; }
    }

    public class SpecialistUpcomingAppointmentDto
    {
        public int AppointmentId { get; set; }
        public string PatientFullName { get; set; } = null!;
        public string ServiceName { get; set; } = null!;
        public DateTime AppointmentDate { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public AppointmentForm Form { get; set; }
        public AppointmentStatus Status { get; set; }
        public decimal Price { get; set; }
        public int DurationMinutes { get; set; }
    }
}
