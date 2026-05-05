using MediatR;
using Microsoft.EntityFrameworkCore;
using SoulMedic.Api.Data;

namespace SoulMedic.Api.Features.Services.Commands.DeleteService
{
    public class DeleteServiceHandler : IRequestHandler<DeleteServiceCommand>
    {
        private readonly ApplicationDbContext _context;
        public DeleteServiceHandler(ApplicationDbContext context)   
        {
            _context = context;
        }

        public async Task Handle(DeleteServiceCommand request, CancellationToken cancellationToken)
        {
            var service = await _context.Services.FirstOrDefaultAsync(s => s.Id == request.Id && s.IsActive, cancellationToken);
            if(service == null)
            {
                throw new KeyNotFoundException($"Service with id: {request.Id} not found.");
            }
            service.IsActive = false;
            await _context.SaveChangesAsync(cancellationToken);
            
        }
    }
}
