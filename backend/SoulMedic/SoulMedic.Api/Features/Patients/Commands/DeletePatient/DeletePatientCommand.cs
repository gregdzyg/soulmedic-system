using MediatR;

namespace SoulMedic.Api.Features.Patients.Commands.DeletePatient
{
    public class DeletePatientCommand : IRequest
    {
        public int Id { get; set; }
    }
}
