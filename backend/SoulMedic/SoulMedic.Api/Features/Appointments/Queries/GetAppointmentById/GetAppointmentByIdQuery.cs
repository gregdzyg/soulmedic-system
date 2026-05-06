using MediatR;
using SoulMedic.Api.Domain.Enums;

namespace SoulMedic.Api.Features.Appointments.Queries.GetAppointmentById
{
    public class GetAppointmentByIdQuery : IRequest<AppointmentDetailsDto>
    {
        public GetAppointmentByIdQuery(int id)
        {
            Id = id;
        }

        public int Id { get; set; }
    }

    public class AppointmentDetailsDto
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public string PatientFullName { get; set; } = null!;
        public int SpecialistServiceId { get; set; }
        public string SpecialistServiceName { get; set; } = null!;
        public int? RoomId { get; set; }
        public string? RoomName { get; set; }
        public int AvailabilitySlotId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public AppointmentForm Form { get; set; }
        public AppointmentStatus Status { get; set; }
    }
}
