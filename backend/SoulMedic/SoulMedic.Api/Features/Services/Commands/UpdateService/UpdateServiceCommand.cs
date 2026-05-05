using MediatR;

namespace SoulMedic.Api.Features.Services.Commands.UpdateService
{
    public class UpdateServiceCommand : IRequest
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
    }
}
