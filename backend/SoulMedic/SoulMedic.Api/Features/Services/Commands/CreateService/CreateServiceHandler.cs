using MediatR;
using SoulMedic.Api.Data;
using SoulMedic.Api.Domain.Entities;

namespace SoulMedic.Api.Features.Services.Commands.CreateService
{
    public class CreateServiceHandler : IRequestHandler<CreateServiceCommand, int>
    {
        private readonly ApplicationDbContext _context;
        public CreateServiceHandler(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(CreateServiceCommand request, CancellationToken cancellationToken)
        {
            var service = new Service
            {
                Name = request.Name,
                Description = request.Description,
                IsActive = true
            };
            _context.Services.Add(service);
            await _context.SaveChangesAsync(cancellationToken);
            return service.Id;
        }
    }
}
