using MediatR;

namespace SoulMedic.Api.Features.Rooms.Commands.UpdateRoom
{
    public class UpdateRoomCommand : IRequest
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int Floor { get; set; }
    }
}
