using MediatR;

namespace SoulMedic.Api.Features.SpecialistServices.Commands.CreateSpecialistService
{
    public class CreateSpecialistServiceCommand : IRequest<int>
    {
        public int SpecialistId { get; set; }
        public int ServiceId { get; set; }
        public int DurationInMinutes { get; set; }
        public decimal Price { get; set; }
    }
}
