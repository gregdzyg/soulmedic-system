using MediatR;
using Microsoft.AspNetCore.Mvc;
using SoulMedic.Api.Features.AvailabilitySlots.Commands.CreateAvailabilitySlot;
using SoulMedic.Api.Features.AvailabilitySlots.Commands.DeleteAvailabilitySlot;
using SoulMedic.Api.Features.AvailabilitySlots.Commands.UpdateAvailabilitySlot;
using SoulMedic.Api.Features.AvailabilitySlots.Queries.GetAvailabilitySlotById;
using SoulMedic.Api.Features.AvailabilitySlots.Queries.GetAvailabilitySlots;
using SoulMedic.Api.Features.AvailabilitySlots.Queries.GetAvailabilitySlotsBySpecialist;
using SoulMedic.Api.Features.AvailabilitySlots.Queries.GetAvailableSlotsBySpecialistService;
using SoulMedic.Api.Features.AvailabilitySlots.Queries.GetNearestAvailableSlots;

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

        [HttpGet("by-specialist-service/{specialistServiceId:int}")]
        public async Task<IActionResult> GetAvailableSlotsBySpecialistService(int specialistServiceId, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetAvailableSlotsBySpecialistServiceQuery { SpecialistServiceId = specialistServiceId }, cancellationToken);
            return Ok(result);
        }

        [HttpGet("nearest")]
        public async Task<IActionResult> GetNearestAvailableSlots(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetNearestAvailableSlotsQuery(), cancellationToken);
            return Ok(result);
        }

        [HttpGet("specialist/{id:int}")]
        public async Task<IActionResult> GetAvailabilitySlotsBySpecialist(int id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new GetAvailabilitySlotsBySpecialistQuery { SpecialistId = id },
                cancellationToken);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetAvailabilitySlotById(int id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetAvailabilitySlotByIdQuery(id), cancellationToken);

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
            try
            {
                await _mediator.Send(command);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (InvalidOperationException exception)
            {
                return Conflict(exception.Message);
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAvailabilitySlot(int id)
        {
            try
            {
                await _mediator.Send(new DeleteAvailabilitySlotCommand { Id = id });
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (InvalidOperationException exception)
            {
                return Conflict(exception.Message);
            }
        }
    }
}
