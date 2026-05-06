using MediatR;

namespace SoulMedic.Api.Features.SpecialistServices.Commands.UpdateSpecialistService
{
    public class UpdateSpecialistServiceCommand : IRequest
    {
        public int Id { get; set; }
        public int SpecialistId { get; set; }
        public int ServiceId { get; set; }
        public int DurationInMinutes { get; set; }
        public decimal Price { get; set; }
    }
}
