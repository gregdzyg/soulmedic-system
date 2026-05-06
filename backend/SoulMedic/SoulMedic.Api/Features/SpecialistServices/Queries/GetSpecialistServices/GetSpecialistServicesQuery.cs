using MediatR;

namespace SoulMedic.Api.Features.SpecialistServices.Queries.GetSpecialistServices
{
    public class GetSpecialistServicesQuery : IRequest<List<SpecialistServiceListItemDto>>
    {
    }

    public class SpecialistServiceListItemDto
    {
        public int Id { get; set; }
        public int SpecialistId { get; set; }
        public string SpecialistFullName { get; set; } = null!;
        public int ServiceId { get; set; }
        public string ServiceName { get; set; } = null!;
        public int DurationInMinutes { get; set; }
        public decimal Price { get; set; }
    }
}
