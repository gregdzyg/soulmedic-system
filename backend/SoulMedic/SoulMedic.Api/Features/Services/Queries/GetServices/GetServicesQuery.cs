using MediatR;

namespace SoulMedic.Api.Features.Services.Queries.GetServices
{
    public class GetServicesQuery : IRequest<List<ServiceListItemDto>>
    {

    }

    public class ServiceListItemDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;

    }
}
