using MediatR;
using SoulMedic.Api.Domain.Enums;

namespace SoulMedic.Api.Features.Patients.Queries.GetPatients
{
    public class GetPatientsQuery : IRequest<List<PatientListItemDto>>
    {
    }

    public class PatientListItemDto
    {
        public int Id { get; set; }
        public string LastName { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public DateTime DateOfBirth { get; set; }
        public Gender? Gender { get; set; }
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Address { get; set; } = null!;
    }
}
