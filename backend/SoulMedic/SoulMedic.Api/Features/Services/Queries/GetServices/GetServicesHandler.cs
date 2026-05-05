using MediatR;
using IServicesProvider = SoulMedic.Api.Providers.Services.IServicesProvider;
namespace SoulMedic.Api.Features.Services.Queries.GetServices
{
    public class GetServicesHandler : IRequestHandler<GetServicesQuery, List<ServiceListItemDto>>
    {
        private readonly IServicesProvider _serviceProvider;
        public GetServicesHandler(IServicesProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task<List<ServiceListItemDto>> Handle(GetServicesQuery request, CancellationToken cancellationToken)
        {
            var services = await _serviceProvider.GetAllAsync();
            var dtos = services.Select(service => new ServiceListItemDto
            {
                Id = service.Id,
                Name = service.Name,
                Description = service.Description
            }).ToList();
            return dtos;
        }
    }
}
