using MediatR;
using SoulMedic.Api.Providers.Appointments;

namespace SoulMedic.Api.Features.Appointments.Queries.GetUpcomingAppointmentsForPatient
{
    public class GetUpcommingAppointmentsForPatientHandler : IRequestHandler<GetUpcomingAppointmentsForPatientQuery, List<UpcomingAppointmentDto>>
    {
        private readonly IAppointmentProvider _appointmentsProvider;
        public GetUpcommingAppointmentsForPatientHandler(IAppointmentProvider appointmentsProvider)
        {
            _appointmentsProvider = appointmentsProvider;
        }

        public async Task<List<UpcomingAppointmentDto>> Handle(GetUpcomingAppointmentsForPatientQuery request, CancellationToken cancellationToken)
        {
            return await _appointmentsProvider.GetUpcomingForPatientAsync(request.PatientId, cancellationToken);
        }
    }
}
