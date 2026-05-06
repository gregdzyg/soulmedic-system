using MediatR;
using SoulMedic.Api.Providers.Appointments;

namespace SoulMedic.Api.Features.Appointments.Queries.GetAppointments
{
    public class GetAppointmentsHandler : IRequestHandler<GetAppointmentsQuery, IEnumerable<AppointmentListItemDto>>
    {
        private readonly IAppointmentProvider _provider;
        public GetAppointmentsHandler(IAppointmentProvider provider)
        {
            _provider = provider;
        }
        public async Task<IEnumerable<AppointmentListItemDto>> Handle(GetAppointmentsQuery request, CancellationToken cancellationToken)
        {
            return await _provider.GetAllAsync(request.Status,cancellationToken);
        }
    }
}
