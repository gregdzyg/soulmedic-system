using MediatR;
using SoulMedic.Api.Features.Appointments.Queries.GetAppointments;
using SoulMedic.Api.Providers.Appointments;

namespace SoulMedic.Api.Features.Appointments.Queries.GetAppointmentsForPatient
{
    public class GetAppointmentsForPatientHandler : IRequestHandler<GetAppointmentsForPatientQuery, List<AppointmentListItemDto>>
    {
        private readonly IAppointmentProvider _provider;

        public GetAppointmentsForPatientHandler(IAppointmentProvider provider)
        {
            _provider = provider;
        }

        public async Task<List<AppointmentListItemDto>> Handle(GetAppointmentsForPatientQuery request, CancellationToken cancellationToken)
        {
            return await _provider.GetForPatientAsync(request.PatientId, cancellationToken);
        }
    }
}
