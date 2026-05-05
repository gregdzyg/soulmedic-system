using MediatR;
using Microsoft.EntityFrameworkCore;
using SoulMedic.Api.Data;

namespace SoulMedic.Api.Features.Rooms.Commands.UpdateRoom
{
    public class UpdateRoomHandler : IRequestHandler<UpdateRoomCommand>
    {
        private readonly ApplicationDbContext _context;

        public UpdateRoomHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task Handle(UpdateRoomCommand request, CancellationToken cancellationToken)
        {
            var room = await _context.Rooms.FirstOrDefaultAsync(r => r.Id == request.Id && r.IsActive, cancellationToken);

            if (room is null)
            {
                throw new KeyNotFoundException($"Room with id: {request.Id} not found.");
            }

            room.Name = request.Name;
            room.Floor = request.Floor;

            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
