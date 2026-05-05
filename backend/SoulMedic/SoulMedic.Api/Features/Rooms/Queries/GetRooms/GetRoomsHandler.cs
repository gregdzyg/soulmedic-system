using MediatR;
using Microsoft.EntityFrameworkCore;
using SoulMedic.Api.Data;
using SoulMedic.Api.Providers.Rooms;

namespace SoulMedic.Api.Features.Rooms.Queries.GetRooms
{
    public class GetRoomsHandler : IRequestHandler<GetRoomsQuery, List<RoomListItemDto>>
    {
        private readonly IRoomsProvider _provider;

        public GetRoomsHandler(IRoomsProvider provider)
        {
            _provider = provider;
        }

        public async Task<List<RoomListItemDto>> Handle(GetRoomsQuery request, CancellationToken cancellationToken)
        {
            var rooms = await _provider.GetAllAsync();
                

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
