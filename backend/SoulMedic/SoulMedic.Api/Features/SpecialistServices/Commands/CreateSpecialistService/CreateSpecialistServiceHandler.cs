using MediatR;
using Microsoft.EntityFrameworkCore;
using SoulMedic.Api.Data;
using SoulMedic.Api.Domain.Entities;

namespace SoulMedic.Api.Features.SpecialistServices.Commands.CreateSpecialistService
{
    public class CreateSpecialistServiceHandler : IRequestHandler<CreateSpecialistServiceCommand, int>
    {
        private readonly ApplicationDbContext _context;

        public CreateSpecialistServiceHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(CreateSpecialistServiceCommand request, CancellationToken cancellationToken)
        {
            Validate(request.Price, request.DurationInMinutes);

            await EnsureSpecialistExistsAsync(request.SpecialistId, cancellationToken);
            await EnsureServiceExistsAsync(request.ServiceId, cancellationToken);

            var existingSpecialistService = await _context.SpecialistServices
                .FirstOrDefaultAsync(specialistService =>
                    specialistService.SpecialistId == request.SpecialistId &&
                    specialistService.ServiceId == request.ServiceId,
                    cancellationToken);

            if (existingSpecialistService is not null)
            {
                if (existingSpecialistService.IsActive)
                {
                    throw new InvalidOperationException("SpecialistService already exists.");
                }

                existingSpecialistService.DurationInMinutes = request.DurationInMinutes;
                existingSpecialistService.Price = request.Price;
                existingSpecialistService.IsActive = true;

                await _context.SaveChangesAsync(cancellationToken);
                return existingSpecialistService.Id;
            }

            var specialistService = new SpecialistService
            {
                SpecialistId = request.SpecialistId,
                ServiceId = request.ServiceId,
                DurationInMinutes = request.DurationInMinutes,
                Price = request.Price,
                IsActive = true
            };

            _context.SpecialistServices.Add(specialistService);
            await _context.SaveChangesAsync(cancellationToken);

            return specialistService.Id;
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
