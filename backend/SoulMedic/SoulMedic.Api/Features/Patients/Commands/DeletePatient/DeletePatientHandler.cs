using MediatR;
using Microsoft.EntityFrameworkCore;
using SoulMedic.Api.Data;

namespace SoulMedic.Api.Features.Patients.Commands.DeletePatient
{
    public class DeletePatientHandler : IRequestHandler<DeletePatientCommand>
    {
        private readonly ApplicationDbContext _context;

        public DeletePatientHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task Handle(DeletePatientCommand request, CancellationToken cancellationToken)
        {
            var patient = await _context.Patients.FirstOrDefaultAsync(p => p.Id == request.Id && p.IsActive, cancellationToken);

            if (patient is null)
            {
                throw new KeyNotFoundException($"Patient with id: {request.Id} not found.");
            }

            patient.IsActive = false;
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
