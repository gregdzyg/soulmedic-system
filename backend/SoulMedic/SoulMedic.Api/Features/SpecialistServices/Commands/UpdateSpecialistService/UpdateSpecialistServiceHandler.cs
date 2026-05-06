using MediatR;
using Microsoft.EntityFrameworkCore;
using SoulMedic.Api.Data;

namespace SoulMedic.Api.Features.SpecialistServices.Commands.UpdateSpecialistService
{
    public class UpdateSpecialistServiceHandler : IRequestHandler<UpdateSpecialistServiceCommand>
    {
        private readonly ApplicationDbContext _context;

        public UpdateSpecialistServiceHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task Handle(UpdateSpecialistServiceCommand request, CancellationToken cancellationToken)
        {
            Validate(request.Price, request.DurationInMinutes);

            var specialistService = await _context.SpecialistServices
                .FirstOrDefaultAsync(item => item.Id == request.Id && item.IsActive, cancellationToken);

            if (specialistService is null)
            {
                throw new KeyNotFoundException($"SpecialistService with id: {request.Id} not found.");
            }

            await EnsureSpecialistExistsAsync(request.SpecialistId, cancellationToken);
            await EnsureServiceExistsAsync(request.ServiceId, cancellationToken);

            var pairAlreadyExists = await _context.SpecialistServices
                .AnyAsync(existing =>
                    existing.Id != request.Id &&
                    existing.SpecialistId == request.SpecialistId &&
                    existing.ServiceId == request.ServiceId,
                    cancellationToken);

            if (pairAlreadyExists)
            {
                throw new InvalidOperationException("SpecialistService already exists.");
            }

            specialistService.SpecialistId = request.SpecialistId;
            specialistService.ServiceId = request.ServiceId;
            specialistService.DurationInMinutes = request.DurationInMinutes;
            specialistService.Price = request.Price;

            await _context.SaveChangesAsync(cancellationToken);
        }

        private void Validate(decimal price, int durationInMinutes)
        {
            if (price < 0)
            {
                throw new ArgumentException("Price must be greater than or equal to 0.");
            }

            if (durationInMinutes <= 0)
            {
                throw new ArgumentException("DurationInMinutes must be greater than 0.");
            }
        }

        private async Task EnsureSpecialistExistsAsync(int specialistId, CancellationToken cancellationToken)
        {
            var exists = await _context.Specialists
                .AnyAsync(specialist => specialist.Id == specialistId && specialist.IsActive, cancellationToken);

            if (!exists)
            {
                throw new KeyNotFoundException($"Specialist with id: {specialistId} not found.");
            }
        }

        private async Task EnsureServiceExistsAsync(int serviceId, CancellationToken cancellationToken)
        {
            var exists = await _context.Services
                .AnyAsync(service => service.Id == serviceId && service.IsActive, cancellationToken);

            if (!exists)
            {
                throw new KeyNotFoundException($"Service with id: {serviceId} not found.");
            }
        }
    }
}
