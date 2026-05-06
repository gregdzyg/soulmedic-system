using MediatR;
using SoulMedic.Api.Providers.AppointmentNotes;

namespace SoulMedic.Api.Features.AppointmentNotes.Queries.GetAppointmentNotes
{
    public class GetAppointmentNotesHandler : IRequestHandler<GetAppointmentNotesQuery, List<AppointmentNoteDto>>
    {
        private readonly IAppointmentNotesProvider _provider;

        public GetAppointmentNotesHandler(IAppointmentNotesProvider provider)
        {
            _provider = provider;
        }

        public async Task<List<AppointmentNoteDto>> Handle(GetAppointmentNotesQuery request, CancellationToken cancellationToken)
        {
            return await _provider.GetAllAsync(cancellationToken);
        }
    }
}
