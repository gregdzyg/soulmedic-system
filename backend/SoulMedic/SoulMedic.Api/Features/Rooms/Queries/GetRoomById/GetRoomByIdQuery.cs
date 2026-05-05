using MediatR;

namespace SoulMedic.Api.Features.Rooms.Queries.GetRoomById
{
    public class GetRoomByIdQuery : IRequest<RoomDto?>
    {
        public int Id { get; set; }

        public GetRoomByIdQuery(int id)
        {
            Id = id;
        }
    }

    public class RoomDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int Floor { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
