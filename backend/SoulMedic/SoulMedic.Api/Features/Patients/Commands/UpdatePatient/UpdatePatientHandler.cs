using MediatR;
using Microsoft.EntityFrameworkCore;
using SoulMedic.Api.Data;

namespace SoulMedic.Api.Features.Patients.Commands.UpdatePatient
{
    public class UpdatePatientHandler : IRequestHandler<UpdatePatientCommand>
    {
        private readonly ApplicationDbContext _context;

        public UpdatePatientHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task Handle(UpdatePatientCommand request, CancellationToken cancellationToken)
        {
            var patient = await _context.Patients.FirstOrDefaultAsync(p => p.Id == request.Id && p.IsActive, cancellationToken);

            if (patient is null)
            {
                throw new KeyNotFoundException($"Patient with id: {request.Id} not found.");
            }

            patient.LastName = request.LastName;
            patient.FirstName = request.FirstName;
            patient.DateOfBirth = request.DateOfBirth;
            patient.Gender = request.Gender;
            patient.Email = request.Email;
            patient.PhoneNumber = request.PhoneNumber;
            patient.Address = request.Address;

            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
