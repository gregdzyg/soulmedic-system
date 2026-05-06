using MediatR;
using Microsoft.EntityFrameworkCore;
using SoulMedic.Api.Data;

namespace SoulMedic.Api.Features.AppointmentRecommendations.Commands.DeleteAppointmentRecommendation
{
    public class DeleteAppointmentRecommendationHandler : IRequestHandler<DeleteAppointmentRecommendationCommand>
    {
        private readonly ApplicationDbContext _context;

        public DeleteAppointmentRecommendationHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task Handle(DeleteAppointmentRecommendationCommand request, CancellationToken cancellationToken)
        {
            var recommendation = await _context.AppointmentRecommendations
                .FirstOrDefaultAsync(appointmentRecommendation => appointmentRecommendation.Id == request.Id, cancellationToken);

            if (recommendation is null)
            {
                throw new KeyNotFoundException($"AppointmentRecommendation with id: {request.Id} not found.");
            }

            _context.AppointmentRecommendations.Remove(recommendation);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
