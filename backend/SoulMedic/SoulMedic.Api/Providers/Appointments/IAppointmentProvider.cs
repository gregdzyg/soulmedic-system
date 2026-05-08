using SoulMedic.Api.Domain.Enums;
using SoulMedic.Api.Features.Appointments.Queries.GetAppointmentById;
using SoulMedic.Api.Features.Appointments.Queries.GetAppointments;

namespace SoulMedic.Api.Providers.Appointments
{
    public interface IAppointmentProvider
    {
        public Task<List<AppointmentListItemDto>> GetAllAsync(AppointmentStatus? status, CancellationToken cancellationToken);
        public Task<AppointmentDetailsDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<List<UpcomingAppointmentDto>> GetUpcomingForPatientAsync(int patientId, CancellationToken cancellationToken);
    }
}
