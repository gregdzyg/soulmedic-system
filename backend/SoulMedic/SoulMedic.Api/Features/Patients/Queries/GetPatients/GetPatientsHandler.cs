using MediatR;
using SoulMedic.Api.Providers.Patients;

namespace SoulMedic.Api.Features.Patients.Queries.GetPatients
{
    public class GetPatientsHandler : IRequestHandler<GetPatientsQuery, List<PatientListItemDto>>
    {
        private readonly IPatientsProvider _provider;

        public GetPatientsHandler(IPatientsProvider provider)
        {
            _provider = provider;
        }

        public async Task<List<PatientListItemDto>> Handle(GetPatientsQuery request, CancellationToken cancellationToken)
        {
            var patients = await _provider.GetAllAsync(cancellationToken);

            var dtos = patients.Select(patient => new PatientListItemDto
            {
                Id = patient.Id,
                LastName = patient.LastName,
                FirstName = patient.FirstName,
                DateOfBirth = patient.DateOfBirth,
                Gender = patient.Gender,
                Email = patient.Email,
                PhoneNumber = patient.PhoneNumber,
                Address = patient.Address
            }).ToList();

            return dtos;
        }
    }
}
