using MediatR;
using Microsoft.EntityFrameworkCore;
using SoulMedic.Api.Data;

namespace SoulMedic.Api.Features.SpecialistServices.Commands.DeleteSpecialistService
{
    public class DeleteSpecialistServiceHandler : IRequestHandler<DeleteSpecialistServiceCommand>
    {
        private readonly ApplicationDbContext _context;

        public DeleteSpecialistServiceHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task Handle(DeleteSpecialistServiceCommand request, CancellationToken cancellationToken)
        {
            var specialistService = await _context.SpecialistServices
                .FirstOrDefaultAsync(item => item.Id == request.Id && item.IsActive, cancellationToken);

            if (specialistService is null)
            {
                throw new KeyNotFoundException($"SpecialistService with id: {request.Id} not found.");
            }

            specialistService.IsActive = false;

            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
