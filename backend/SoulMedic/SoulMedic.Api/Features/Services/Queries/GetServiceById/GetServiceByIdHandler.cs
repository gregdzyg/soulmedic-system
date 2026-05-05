using MediatR;
using IServicesProvider = SoulMedic.Api.Providers.Services.IServicesProvider;
namespace SoulMedic.Api.Features.Services.Queries.GetServiceById
{
    public class GetServiceByIdHandler : IRequestHandler<GetServiceByIdQuery, ServiceDto?>
    {
        
        private readonly IServicesProvider _serviceProvider;
        public GetServiceByIdHandler(IServicesProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task<ServiceDto?> Handle(GetServiceByIdQuery request, CancellationToken cancellationToken)
        {
            var service = await _serviceProvider.GetByIdAsync(request.Id);
            if (service == null) return null;
            return new ServiceDto
            {
                Id = service.Id,
                Name = service.Name,
                Description = service.Description
            };
        }
    }
}
