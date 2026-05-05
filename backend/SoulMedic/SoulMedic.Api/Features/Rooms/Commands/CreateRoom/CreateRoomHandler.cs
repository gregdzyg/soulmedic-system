using MediatR;
using SoulMedic.Api.Data;
using SoulMedic.Api.Domain.Entities;

namespace SoulMedic.Api.Features.Rooms.Commands.CreateRoom
{
    public class CreateRoomHandler : IRequestHandler<CreateRoomCommand, int>
    {
        private readonly ApplicationDbContext _context;

        public CreateRoomHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(CreateRoomCommand request, CancellationToken cancellationToken)
        {
            var room = new Room
            {
                Name = request.Name,
                Floor = request.Floor,
                IsActive = true
            };

            _context.Rooms.Add(room);
            await _context.SaveChangesAsync(cancellationToken);

            return room.Id;
        }
    }
}
