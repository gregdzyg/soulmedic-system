using MediatR;
using SoulMedic.Api.Domain.Enums;

namespace SoulMedic.Api.Features.Appointments.Commands.CreateAppointmentCommand
{
    public class CreateAppointmentCommand : IRequest<int>
    {
        public int PatientId { get; set; }
        public int SpecialistServiceId { get; set; }
        public int? RoomId { get; set; }
        public int AvailabilitySlotId { get; set; }
        public AppointmentForm Form { get; set; }
    }
}
