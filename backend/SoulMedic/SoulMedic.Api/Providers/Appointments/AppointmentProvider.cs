using Microsoft.EntityFrameworkCore;
using SoulMedic.Api.Data;
using SoulMedic.Api.Domain.Entities;
using SoulMedic.Api.Domain.Enums;
using SoulMedic.Api.Features.Appointments.Queries.GetAppointmentById;
using SoulMedic.Api.Features.Appointments.Queries.GetAppointments;

namespace SoulMedic.Api.Providers.Appointments
{
    public class AppointmentProvider : IAppointmentProvider
    {
        private readonly ApplicationDbContext _context;

        public AppointmentProvider(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<AppointmentListItemDto>> GetAllAsync(AppointmentStatus? status, CancellationToken cancellationToken)
        {
            var query = _context.Appointments
                .AsNoTracking()
                .Include(a => a.Patient)
                .Include(a => a.SpecialistService)
                    .ThenInclude(ss => ss.Specialist)
                .Include(a => a.SpecialistService)
                    .ThenInclude(ss => ss.Service)
                .Include(a => a.AvailabilitySlot)
                .Include(a => a.Room)
                .AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(appointment => appointment.Status == status.Value);
            }

            return await query
                .OrderBy(appointment => appointment.AvailabilitySlot.StartTime)
                .Select(appointment => new AppointmentListItemDto
                {
                    Id = appointment.Id,
                    PatientFullName = appointment.Patient.FirstName + " " + appointment.Patient.LastName,
                    SpecialistFullName = appointment.SpecialistService.Specialist.FirstName + " " + appointment.SpecialistService.Specialist.LastName,
                    ServiceName = appointment.SpecialistService.Service.Name,
                    StartTime = appointment.AvailabilitySlot.StartTime,
                    EndTime = appointment.AvailabilitySlot.EndTime,
                    Form = appointment.Form,
                    Status = appointment.Status,
                    RoomName = appointment.Room != null ? appointment.Room.Name : null
                })
                .ToListAsync();
        }

        public async Task<List<AppointmentListItemDto>> GetForPatientAsync(int patientId, CancellationToken cancellationToken)
        {
            return await _context.Appointments
                .AsNoTracking()
                .Include(a => a.Patient)
                .Include(a => a.SpecialistService)
                    .ThenInclude(ss => ss.Specialist)
                .Include(a => a.SpecialistService)
                    .ThenInclude(ss => ss.Service)
                .Include(a => a.AvailabilitySlot)
                .Include(a => a.Room)
                .Where(appointment => appointment.PatientId == patientId)
                .OrderBy(appointment => appointment.AvailabilitySlot.StartTime)
                .Select(appointment => new AppointmentListItemDto
                {
                    Id = appointment.Id,
                    PatientFullName = appointment.Patient.FirstName + " " + appointment.Patient.LastName,
                    SpecialistFullName = appointment.SpecialistService.Specialist.FirstName + " " + appointment.SpecialistService.Specialist.LastName,
                    ServiceName = appointment.SpecialistService.Service.Name,
                    StartTime = appointment.AvailabilitySlot.StartTime,
                    EndTime = appointment.AvailabilitySlot.EndTime,
                    Form = appointment.Form,
                    Status = appointment.Status,
                    RoomName = appointment.Room != null ? appointment.Room.Name : null
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<AppointmentDetailsDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            var appointment = await _context.Appointments
                .AsNoTracking()
                .Include(a => a.Patient)
                .Include(a => a.SpecialistService)
                    .ThenInclude(ss => ss.Specialist)
                .Include(a => a.SpecialistService)
                    .ThenInclude(ss => ss.Service)
                .Include(a => a.AvailabilitySlot)
                .Include(a => a.Room)
                .FirstOrDefaultAsync(appointment => appointment.Id == id);

            if (appointment == null)
            {
                return null;
            }

            return new AppointmentDetailsDto
            {
                Id = appointment.Id,
                PatientId = appointment.PatientId,
                PatientFullName = appointment.Patient.FirstName + " " + appointment.Patient.LastName,
                SpecialistServiceId = appointment.SpecialistServiceId,
                SpecialistServiceName = appointment.SpecialistService.Service.Name,
                RoomId = appointment.RoomId,
                RoomName = appointment.Room != null ? appointment.Room.Name : null,
                AvailabilitySlotId = appointment.AvailabilitySlotId,
                StartTime = appointment.AvailabilitySlot.StartTime,
                EndTime = appointment.AvailabilitySlot.EndTime,
                Form = appointment.Form,
                Status = appointment.Status
            };
        }

        public async Task<List<UpcomingAppointmentDto>> GetUpcomingForPatientAsync(int patientId, CancellationToken cancellationToken)
        {
            return await _context.Appointments
                .AsNoTracking()
                .Where(a => a.PatientId == patientId)
                .Where(a => a.Status == AppointmentStatus.Scheduled)
                .Where(a => a.AvailabilitySlot.StartTime >= DateTime.UtcNow)
                .OrderBy(a => a.AvailabilitySlot.StartTime)
                .Take(3)
                .Select(a => new UpcomingAppointmentDto
                {
                    Id = a.Id,
                    SpecialistFullName =
                a.SpecialistService.Specialist.FirstName + " " +
                a.SpecialistService.Specialist.LastName,
                    Specialization = a.SpecialistService.Specialist.Specialization.Name,
                    SpecialistProfilePictureUrl = a.SpecialistService.Specialist.ProfilePictureUrl,
                    StartTime = a.AvailabilitySlot.StartTime,
                    Form = a.Form,
                    Status = a.Status
                })
        .ToListAsync(cancellationToken);
        }

        public async Task<List<Appointment>> GetUpcomingForSpecialistAsync(int specialistId, CancellationToken cancellationToken)
        {
            return await _context.Appointments
                .AsNoTracking()
                .Include(a => a.Patient)
                .Include(a => a.SpecialistService)
                    .ThenInclude(ss => ss.Service)
                .Include(a => a.AvailabilitySlot)
                .Where(a => a.SpecialistService.SpecialistId == specialistId)
                .Where(a => a.Status == AppointmentStatus.Scheduled)
                .Where(a => a.AvailabilitySlot.StartTime >= DateTime.UtcNow)
                .OrderBy(a => a.AvailabilitySlot.StartTime)
                .ToListAsync(cancellationToken);
        }
    }
}
