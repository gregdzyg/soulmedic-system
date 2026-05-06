using MediatR;
using Microsoft.EntityFrameworkCore;
using SoulMedic.Api.Data;
using SoulMedic.Api.Domain.Entities;

namespace SoulMedic.Api.Features.AppointmentRecommendations.Commands.CreateAppointmentRecommendation
{
    public class CreateAppointmentRecommendationHandler : IRequestHandler<CreateAppointmentRecommendationCommand, int>
    {
        private readonly ApplicationDbContext _context;

        public CreateAppointmentRecommendationHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(CreateAppointmentRecommendationCommand request, CancellationToken cancellationToken)
        {
            ValidateContent(request.Content);
            await EnsureAppointmentExistsAsync(request.AppointmentId, cancellationToken);
            await EnsureAppointmentRecommendationDoesNotExistAsync(request.AppointmentId, cancellationToken);

            var recommendation = new AppointmentRecommendation
            {
                AppointmentId = request.AppointmentId,
                Content = request.Content
            };

            _context.AppointmentRecommendations.Add(recommendation);
            await _context.SaveChangesAsync(cancellationToken);

            return recommendation.Id;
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

        private async Task EnsureAppointmentRecommendationDoesNotExistAsync(int appointmentId, CancellationToken cancellationToken)
        {
            var exists = await _context.AppointmentRecommendations
                .AnyAsync(recommendation => recommendation.AppointmentId == appointmentId, cancellationToken);

            if (exists)
            {
                throw new InvalidOperationException($"AppointmentRecommendation for appointment with id: {appointmentId} already exists.");
            }
        }
    }
}
