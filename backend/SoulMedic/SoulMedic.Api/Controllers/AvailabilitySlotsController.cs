using MediatR;
using Microsoft.AspNetCore.Mvc;
using SoulMedic.Api.Features.AvailabilitySlots.Commands.CreateAvailabilitySlot;
using SoulMedic.Api.Features.AvailabilitySlots.Commands.DeleteAvailabilitySlot;
using SoulMedic.Api.Features.AvailabilitySlots.Commands.UpdateAvailabilitySlot;
using SoulMedic.Api.Features.AvailabilitySlots.Queries.GetAvailabilitySlotById;
using SoulMedic.Api.Features.AvailabilitySlots.Queries.GetAvailabilitySlots;

namespace SoulMedic.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AvailabilitySlotsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AvailabilitySlotsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAvailabilitySlots()
        {
            var result = await _mediator.Send(new GetAvailabilitySlotsQuery());
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetAvailabilitySlotById(int id)
        {
            var result = await _mediator.Send(new GetAvailabilitySlotByIdQuery(id));

            if (result is null)
                return NotFound();

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAvailabilitySlot([FromBody] CreateAvailabilitySlotCommand command)
        {
            var newId = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetAvailabilitySlotById), new { id = newId }, newId);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAvailabilitySlot(int id, [FromBody] UpdateAvailabilitySlotCommand command)
        {
            command.Id = id;
            await _mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAvailabilitySlot(int id)
        {
            await _mediator.Send(new DeleteAvailabilitySlotCommand { Id = id });
            return NoContent();
        }
    }
}
