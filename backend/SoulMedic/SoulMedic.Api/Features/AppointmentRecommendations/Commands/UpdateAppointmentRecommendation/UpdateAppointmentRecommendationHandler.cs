using MediatR;
using Microsoft.EntityFrameworkCore;
using SoulMedic.Api.Data;

namespace SoulMedic.Api.Features.AppointmentRecommendations.Commands.UpdateAppointmentRecommendation
{
    public class UpdateAppointmentRecommendationHandler : IRequestHandler<UpdateAppointmentRecommendationCommand>
    {
        private readonly ApplicationDbContext _context;

        public UpdateAppointmentRecommendationHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task Handle(UpdateAppointmentRecommendationCommand request, CancellationToken cancellationToken)
        {
            ValidateContent(request.Content);

            var recommendation = await _context.AppointmentRecommendations
                .FirstOrDefaultAsync(appointmentRecommendation => appointmentRecommendation.Id == request.Id, cancellationToken);

            if (recommendation is null)
            {
                throw new KeyNotFoundException($"AppointmentRecommendation with id: {request.Id} not found.");
            }

            await EnsureAppointmentExistsAsync(request.AppointmentId, cancellationToken);
            await EnsureAppointmentRecommendationDoesNotExistAsync(request.Id, request.AppointmentId, cancellationToken);

            recommendation.AppointmentId = request.AppointmentId;
            recommendation.Content = request.Content;
            await _context.SaveChangesAsync(cancellationToken);
        }

        private static void ValidateContent(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                throw new ArgumentException("Content is required.");
            }
        }

        private async Task EnsureAppointmentExistsAsync(int appointmentId, CancellationToken cancellationToken)
        {
            var exists = await _context.Appointments
                .AnyAsync(appointment => appointment.Id == appointmentId, cancellationToken);

            if (!exists)
            {
                throw new KeyNotFoundException($"Appointment with id: {appointmentId} not found.");
            }
        }

        private async Task EnsureAppointmentRecommendationDoesNotExistAsync(int id, int appointmentId, CancellationToken cancellationToken)
        {
            var exists = await _context.AppointmentRecommendations
                .AnyAsync(recommendation => recommendation.Id != id && recommendation.AppointmentId == appointmentId, cancellationToken);

            if (exists)
            {
                throw new InvalidOperationException($"AppointmentRecommendation for appointment with id: {appointmentId} already exists.");
            }
        }
    }
}
