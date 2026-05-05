using MediatR;

namespace SoulMedic.Api.Features.Services.Commands.CreateService
{
    public class CreateServiceCommand : IRequest<int>
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!; 
    }
}
