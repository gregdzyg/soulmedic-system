using MediatR;
using SoulMedic.Api.Providers.Appointments;


namespace SoulMedic.Api.Features.Appointments.Queries.GetAppointmentById
{
    public class GetAppointmentByIdHandler : IRequestHandler<GetAppointmentByIdQuery, AppointmentDetailsDto?>
    {
        private readonly IAppointmentProvider _appointmentsProvider;
        public GetAppointmentByIdHandler(IAppointmentProvider appointmentsProvider)
        {
            _appointmentsProvider = appointmentsProvider;
        }
        public async Task<AppointmentDetailsDto?> Handle(GetAppointmentByIdQuery request, CancellationToken cancellationToken)
        {
            return await _appointmentsProvider.GetByIdAsync(request.Id, cancellationToken);
        }
    }
}
