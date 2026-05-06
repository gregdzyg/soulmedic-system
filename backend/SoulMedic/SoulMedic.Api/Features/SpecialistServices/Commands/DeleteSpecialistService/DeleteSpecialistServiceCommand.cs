using MediatR;

namespace SoulMedic.Api.Features.SpecialistServices.Commands.DeleteSpecialistService
{
    public class DeleteSpecialistServiceCommand : IRequest
    {
        public int Id { get; set; }
    }
}
