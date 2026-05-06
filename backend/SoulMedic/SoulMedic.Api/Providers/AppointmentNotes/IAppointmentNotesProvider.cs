using SoulMedic.Api.Features.AppointmentNotes.Queries.GetAppointmentNotes;

namespace SoulMedic.Api.Providers.AppointmentNotes
{
    public interface IAppointmentNotesProvider
    {
        Task<List<AppointmentNoteDto>> GetAllAsync(CancellationToken cancellationToken);
        Task<AppointmentNoteDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<AppointmentNoteDto?> GetByAppointmentIdAsync(int appointmentId, CancellationToken cancellationToken);
    }
}
