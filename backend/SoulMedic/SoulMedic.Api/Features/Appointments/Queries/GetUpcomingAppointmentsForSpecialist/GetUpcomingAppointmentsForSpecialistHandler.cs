using MediatR;
using SoulMedic.Api.Providers.Appointments;

namespace SoulMedic.Api.Features.Appointments.Queries.GetUpcomingAppointmentsForSpecialist
{
    public class GetUpcomingAppointmentsForSpecialistHandler
        : IRequestHandler<GetUpcomingAppointmentsForSpecialistQuery, List<SpecialistUpcomingAppointmentDto>>
    {
        private readonly IAppointmentProvider _appointmentsProvider;

        public GetUpcomingAppointmentsForSpecialistHandler(IAppointmentProvider appointmentsProvider)
        {
            _appointmentsProvider = appointmentsProvider;
        }

        public async Task<List<SpecialistUpcomingAppointmentDto>> Handle(
            GetUpcomingAppointmentsForSpecialistQuery request,
            CancellationToken cancellationToken)
        {
            var appointments = await _appointmentsProvider
                .GetUpcomingForSpecialistAsync(request.SpecialistId, cancellationToken);

            return appointments.Select(appointment => new SpecialistUpcomingAppointmentDto
            {
                AppointmentId = appointment.Id,
                PatientFullName = appointment.Patient.FirstName + " " + appointment.Patient.LastName,
                ServiceName = appointment.SpecialistService.Service.Name,
                AppointmentDate = appointment.AvailabilitySlot.StartTime.Date,
                StartTime = appointment.AvailabilitySlot.StartTime,
                EndTime = appointment.AvailabilitySlot.EndTime,
                Form = appointment.Form,
                Status = appointment.Status,
                Price = appointment.SpecialistService.Price,
                DurationMinutes = appointment.SpecialistService.DurationInMinutes
            }).ToList();
        }
    }
}
