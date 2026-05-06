using MediatR;
using SoulMedic.Api.Features.AppointmentNotes.Queries.GetAppointmentNotes;
using SoulMedic.Api.Providers.AppointmentNotes;

namespace SoulMedic.Api.Features.AppointmentNotes.Queries.GetAppointmentNoteById
{
    public class GetAppointmentNoteByIdHandler : IRequestHandler<GetAppointmentNoteByIdQuery, AppointmentNoteDto?>
    {
        private readonly IAppointmentNotesProvider _provider;

        public GetAppointmentNoteByIdHandler(IAppointmentNotesProvider provider)
        {
            _provider = provider;
        }

        public async Task<AppointmentNoteDto?> Handle(GetAppointmentNoteByIdQuery request, CancellationToken cancellationToken)
        {
            return await _provider.GetByIdAsync(request.Id, cancellationToken);
        }
    }
}
