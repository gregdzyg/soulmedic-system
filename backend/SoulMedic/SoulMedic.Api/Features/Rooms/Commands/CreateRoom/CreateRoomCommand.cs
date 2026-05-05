using MediatR;

namespace SoulMedic.Api.Features.Rooms.Commands.CreateRoom
{
    public class CreateRoomCommand : IRequest<int>
    {
        public string Name { get; set; } = null!;
        public int Floor { get; set; }
    }
}
