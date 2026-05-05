using MediatR;

namespace SoulMedic.Api.Features.Services.Queries.GetServiceById
{
    public class GetServiceByIdQuery : IRequest<ServiceDto?>
    {
        public int Id { get; set; }
        public GetServiceByIdQuery(int id)
        {
            Id = id;
        }
    }

    public class ServiceDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
    }
}
