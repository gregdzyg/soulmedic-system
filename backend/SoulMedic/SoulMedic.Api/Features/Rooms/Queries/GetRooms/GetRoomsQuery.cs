using MediatR;

namespace SoulMedic.Api.Features.Rooms.Queries.GetRooms
{
    public class GetRoomsQuery : IRequest<List<RoomListItemDto>>
    {
    }

    public class RoomListItemDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int Floor { get; set; }
    }
}
