using MediatR;
using Microsoft.EntityFrameworkCore;
using SoulMedic.Api.Data;

namespace SoulMedic.Api.Features.Rooms.Queries.GetRooms
{
    public class GetRoomsHandler : IRequestHandler<GetRoomsQuery, List<RoomListItemDto>>
    {
        private readonly ApplicationDbContext _context;

        public GetRoomsHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<RoomListItemDto>> Handle(GetRoomsQuery request, CancellationToken cancellationToken)
        {
            var rooms = await _context.Rooms
                .AsNoTracking()
                .Where(r => r.IsActive)
                .OrderBy(r => r.Floor)
                .ThenBy(r => r.Name)
                .ToListAsync(cancellationToken);

            var dtos = rooms.Select(room => new RoomListItemDto
            {
                Id = room.Id,
                Name = room.Name,
                Floor = room.Floor
            }).ToList();

            return dtos;
        }
    }
}
