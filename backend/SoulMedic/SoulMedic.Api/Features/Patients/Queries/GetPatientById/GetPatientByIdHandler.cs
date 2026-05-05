using MediatR;
using SoulMedic.Api.Providers.Patients;

namespace SoulMedic.Api.Features.Patients.Queries.GetPatientById
{
    public class GetPatientByIdHandler : IRequestHandler<GetPatientByIdQuery, PatientDto?>
    {
        private readonly IPatientsProvider _provider;

        public GetPatientByIdHandler(IPatientsProvider provider)
        {
            _provider = provider;
        }

        public async Task<PatientDto?> Handle(GetPatientByIdQuery request, CancellationToken cancellationToken)
        {
            var patient = await _provider.GetByIdAsync(request.Id, cancellationToken);

            if (patient is null)
                return null;

            return new PatientDto
            {
                Id = patient.Id,
                LastName = patient.LastName,
                FirstName = patient.FirstName,
                DateOfBirth = patient.DateOfBirth,
                Gender = patient.Gender,
                Email = patient.Email,
                PhoneNumber = patient.PhoneNumber,
                Address = patient.Address
            };
        }
    }
}
