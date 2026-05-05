using MediatR;
using Microsoft.EntityFrameworkCore;
using SoulMedic.Api.Data;

namespace SoulMedic.Api.Features.Services.Commands.UpdateService
{
    public class UpdateServiceHandler : IRequestHandler<UpdateServiceCommand>
    {
        private readonly ApplicationDbContext _context;
        public UpdateServiceHandler(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task Handle(UpdateServiceCommand request, CancellationToken cancellationToken)
        {
            var service = await _context.Services.FirstOrDefaultAsync(s => s.Id == request.Id && s.IsActive, cancellationToken);
            if(service == null)
            {
                throw new KeyNotFoundException($"Service with id: {request.Id} not found.");
            }

            service.Name = request.Name;
            service.Description = request.Description;
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
