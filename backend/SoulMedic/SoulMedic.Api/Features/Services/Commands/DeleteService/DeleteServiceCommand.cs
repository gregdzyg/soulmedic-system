using MediatR;

namespace SoulMedic.Api.Features.Services.Commands.DeleteService
{
    public class DeleteServiceCommand : IRequest
    {
        public int Id { get; set; }

    }
}
