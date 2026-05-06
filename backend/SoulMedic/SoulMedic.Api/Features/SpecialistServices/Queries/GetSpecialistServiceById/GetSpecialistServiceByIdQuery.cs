using MediatR;

namespace SoulMedic.Api.Features.SpecialistServices.Queries.GetSpecialistServiceById
{
    public class GetSpecialistServiceByIdQuery : IRequest<SpecialistServiceDto?>
    {
        public int Id { get; set; }

        public GetSpecialistServiceByIdQuery(int id)
        {
            Id = id;
        }
    }

    public class SpecialistServiceDto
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
