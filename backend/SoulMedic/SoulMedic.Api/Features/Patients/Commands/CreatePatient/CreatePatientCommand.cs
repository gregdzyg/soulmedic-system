using MediatR;
using SoulMedic.Api.Domain.Enums;

namespace SoulMedic.Api.Features.Patients.Commands.CreatePatient
{
    public class CreatePatientCommand : IRequest<int>
    {
        public string LastName { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public DateTime DateOfBirth { get; set; }
        public Gender? Gender { get; set; }
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Address { get; set; } = null!;
    }
}
