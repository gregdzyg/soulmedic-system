using MediatR;
using Microsoft.EntityFrameworkCore;
using SoulMedic.Api.Data;

namespace SoulMedic.Api.Features.Rooms.Queries.GetRoomById
{
    public class GetRoomByIdHandler : IRequestHandler<GetRoomByIdQuery, RoomDto?>
    {
        private readonly ApplicationDbContext _context;

        public GetRoomByIdHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<RoomDto?> Handle(GetRoomByIdQuery request, CancellationToken cancellationToken)
        {
            var room = await _context.Rooms
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == request.Id && r.IsActive, cancellationToken);

            if (room is null)
                return null;

            return new RoomDto
            {
                Id = room.Id,
                Name = room.Name,
                Floor = room.Floor,
                CreatedAt = room.CreatedAt
            };
        }
    }
}
