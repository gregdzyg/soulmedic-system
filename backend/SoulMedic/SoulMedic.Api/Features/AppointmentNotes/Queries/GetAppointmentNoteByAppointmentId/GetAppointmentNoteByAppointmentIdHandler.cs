using MediatR;
using SoulMedic.Api.Features.AppointmentNotes.Queries.GetAppointmentNotes;
using SoulMedic.Api.Providers.AppointmentNotes;

namespace SoulMedic.Api.Features.AppointmentNotes.Queries.GetAppointmentNoteByAppointmentId
{
    public class GetAppointmentNoteByAppointmentIdHandler : IRequestHandler<GetAppointmentNoteByAppointmentIdQuery, AppointmentNoteDto?>
    {
        private readonly IAppointmentNotesProvider _provider;

        public GetAppointmentNoteByAppointmentIdHandler(IAppointmentNotesProvider provider)
        {
            _provider = provider;
        }

        public async Task<AppointmentNoteDto?> Handle(GetAppointmentNoteByAppointmentIdQuery request, CancellationToken cancellationToken)
        {
            return await _provider.GetByAppointmentIdAsync(request.AppointmentId, cancellationToken);
        }
    }
}
