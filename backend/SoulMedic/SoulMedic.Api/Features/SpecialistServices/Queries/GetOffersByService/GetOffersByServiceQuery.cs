using MediatR;

namespace SoulMedic.Api.Features.SpecialistServices.Queries.GetOffersByService
{
    public class GetOffersByServiceQuery : IRequest<List<SpecialistServiceOfferDto>>
    {
        public int ServiceId { get; set; }
    }
    public class SpecialistServiceOfferDto
    {
        public int ServiceId { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public int SpecialistServiceId { get; set; }
        public int SpecialistId { get; set; }
        public string SpecialistFullName { get; set; } = string.Empty;
        public string SpecializationName { get; set; } = string.Empty;
        public string? ProfilePictureUrl { get; set; }
        public string? SpecialistBio { get; set; }
        public decimal Price { get; set; }
        public int DurationMinutes { get; set; }
    }
}
