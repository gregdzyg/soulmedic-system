using MediatR;
using Microsoft.EntityFrameworkCore;
using SoulMedic.Api.Data;
using SoulMedic.Api.Providers.Rooms;

namespace SoulMedic.Api.Features.Rooms.Queries.GetRoomById
{
    public class GetRoomByIdHandler : IRequestHandler<GetRoomByIdQuery, RoomDto?>
    {
        private readonly IRoomsProvider _provider;

        public GetRoomByIdHandler(IRoomsProvider provider)
        {
            _provider = provider;
        }

        public async Task<RoomDto?> Handle(GetRoomByIdQuery request, CancellationToken cancellationToken)
        {
            var room = await _provider.GetByIdAsync(request.Id);

            if (room is null)
                return null;

            return new RoomDto
            {
                Id = room.Id,
                Name = room.Name,
                Floor = room.Floor
            };
        }
    }
}
