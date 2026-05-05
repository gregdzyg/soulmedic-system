using MediatR;
using Microsoft.AspNetCore.Mvc;
using SoulMedic.Api.Features.Rooms.Commands.CreateRoom;
using SoulMedic.Api.Features.Rooms.Commands.DeleteRoom;
using SoulMedic.Api.Features.Rooms.Commands.UpdateRoom;
using SoulMedic.Api.Features.Rooms.Queries.GetRoomById;
using SoulMedic.Api.Features.Rooms.Queries.GetRooms;

namespace SoulMedic.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RoomsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetRooms()
        {
            var result = await _mediator.Send(new GetRoomsQuery());
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetRoomById(int id)
        {
            var result = await _mediator.Send(new GetRoomByIdQuery(id));

            if (result is null)
                return NotFound();

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRoom([FromBody] CreateRoomCommand command)
        {
            var newId = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetRoomById), new { id = newId }, newId);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateRoom(int id, [FromBody] UpdateRoomCommand command)
        {
            command.Id = id;
            await _mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteRoom(int id)
        {
            await _mediator.Send(new DeleteRoomCommand { Id = id });
            return NoContent();
        }
    }
}
