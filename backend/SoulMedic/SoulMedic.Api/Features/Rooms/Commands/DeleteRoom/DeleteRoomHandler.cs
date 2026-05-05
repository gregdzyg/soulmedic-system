using MediatR;
using Microsoft.EntityFrameworkCore;
using SoulMedic.Api.Data;

namespace SoulMedic.Api.Features.Rooms.Commands.DeleteRoom
{
    public class DeleteRoomHandler : IRequestHandler<DeleteRoomCommand>
    {
        private readonly ApplicationDbContext _context;

        public DeleteRoomHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task Handle(DeleteRoomCommand request, CancellationToken cancellationToken)
        {
            var room = await _context.Rooms.FirstOrDefaultAsync(r => r.Id == request.Id && r.IsActive, cancellationToken);

            if (room is null)
            {
                throw new KeyNotFoundException($"Room with id: {request.Id} not found.");
            }

            room.IsActive = false;
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
