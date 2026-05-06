using MediatR;
using Microsoft.EntityFrameworkCore;
using SoulMedic.Api.Data;
using SoulMedic.Api.Domain.Entities;
using SoulMedic.Api.Domain.Enums;

namespace SoulMedic.Api.Features.Appointments.Commands.CreateAppointmentCommand
{
    public class CreateAppointmentHandler : IRequestHandler<CreateAppointmentCommand, int>
    {
        private readonly ApplicationDbContext _context;
        public CreateAppointmentHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(CreateAppointmentCommand request, CancellationToken cancellationToken)
        {
            await EnsurePatientExistsAsync(request.PatientId, cancellationToken);
            await ValidateRoomForAppointmentFormAsync(request.RoomId, request.Form, cancellationToken);
            var specialistService = await GetSpecialistServiceAsync(request.SpecialistServiceId, cancellationToken);
            var availabilitySlot = await GetAvailabilitySlotAsync(request.AvailabilitySlotId, cancellationToken);
            ValidateAppointmentConsistency(specialistService, availabilitySlot);

            var appointment = new Appointment
            {
                PatientId = request.PatientId,
                SpecialistServiceId = request.SpecialistServiceId,
                RoomId = request.RoomId,
                AvailabilitySlotId = request.AvailabilitySlotId,
                Form = request.Form,
                Status = AppointmentStatus.Scheduled
            };
            availabilitySlot.IsAvailable = false; // Mark the slot as unavailable

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync(cancellationToken);

            return appointment.Id;  
        }


        private async Task EnsurePatientExistsAsync(int patientId, CancellationToken cancellationToken)
        {
            var exists = await _context.Patients
                .AnyAsync(patient => patient.Id == patientId && patient.IsActive, cancellationToken);

            if (!exists)
            {
                throw new KeyNotFoundException($"Patient with id: {patientId} not found.");
            }
        }

        private async Task<SpecialistService> GetSpecialistServiceAsync(int specialistServiceId, CancellationToken cancellationToken = default)
        {
            var specialistService = await _context.SpecialistServices
                .FirstOrDefaultAsync(service => service.Id == specialistServiceId && service.IsActive, cancellationToken);
            if (specialistService == null)
            {
                throw new KeyNotFoundException($"SpecialistService with id: {specialistServiceId} not found.");
            }
            return specialistService;
        }
        private async Task<AvailabilitySlot> GetAvailabilitySlotAsync(int availabilitySlotId, CancellationToken cancellationToken)
        {
            var availabilitySlot = await _context.AvailabilitySlots
                .FirstOrDefaultAsync(slot => slot.Id == availabilitySlotId && slot.IsActive && slot.IsAvailable, cancellationToken);
            if (availabilitySlot == null)
            {
                throw new KeyNotFoundException($"AvailabilitySlot with id: {availabilitySlotId} not found.");
            }
            return availabilitySlot;    
        }

        private async Task ValidateRoomForAppointmentFormAsync(int? roomId, AppointmentForm form, CancellationToken cancellationToken)
        {
            if(form == AppointmentForm.InOffice && roomId == null)
            {
                throw new ArgumentException("RoomId must be provided for in-office appointments.");
            }
            if(form != AppointmentForm.InOffice && roomId != null)
            {
                throw new ArgumentException("RoomId should be null for non in-office appointments.");
            }
            if(roomId == null)
            {
                return; // No need to check for room existence if it's not provided
            }
            var exists = await _context.Rooms
                .AnyAsync(room => room.Id == roomId && room.IsActive, cancellationToken);
            if (!exists)
            {
                throw new KeyNotFoundException($"Room with id: {roomId} not found.");
            }

        }

        private void ValidateAppointmentConsistency(SpecialistService specialistService, AvailabilitySlot availabilitySlot)
        {
            if (specialistService.SpecialistId != availabilitySlot.SpecialistId)
            {
                throw new InvalidOperationException("Availability slot does not belong to selected specialist.");
            }
        }
    }
}
