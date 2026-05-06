using MediatR;
using Microsoft.AspNetCore.Mvc;
using SoulMedic.Api.Features.AppointmentNotes.Commands.CreateAppointmentNote;
using SoulMedic.Api.Features.AppointmentNotes.Commands.DeleteAppointmentNote;
using SoulMedic.Api.Features.AppointmentNotes.Commands.UpdateAppointmentNote;
using SoulMedic.Api.Features.AppointmentNotes.Queries.GetAppointmentNoteByAppointmentId;
using SoulMedic.Api.Features.AppointmentNotes.Queries.GetAppointmentNoteById;
using SoulMedic.Api.Features.AppointmentNotes.Queries.GetAppointmentNotes;

namespace SoulMedic.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentNotesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AppointmentNotesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAppointmentNotes()
        {
            var result = await _mediator.Send(new GetAppointmentNotesQuery());
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetAppointmentNoteById(int id)
        {
            var result = await _mediator.Send(new GetAppointmentNoteByIdQuery(id));

            if (result is null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpGet("by-appointment/{appointmentId:int}")]
        public async Task<IActionResult> GetAppointmentNoteByAppointmentId(int appointmentId)
        {
            var result = await _mediator.Send(new GetAppointmentNoteByAppointmentIdQuery(appointmentId));

            if (result is null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAppointmentNote([FromBody] CreateAppointmentNoteCommand command)
        {
            var newId = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetAppointmentNoteById), new { id = newId }, newId);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAppointmentNote(int id, [FromBody] UpdateAppointmentNoteCommand command)
        {
            command.Id = id;
            await _mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAppointmentNote(int id)
        {
            await _mediator.Send(new DeleteAppointmentNoteCommand { Id = id });
            return NoContent();
        }
    }
}
