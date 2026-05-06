using MediatR;
using Microsoft.AspNetCore.Mvc;
using SoulMedic.Api.Features.AppointmentRecommendations.Commands.CreateAppointmentRecommendation;
using SoulMedic.Api.Features.AppointmentRecommendations.Commands.DeleteAppointmentRecommendation;
using SoulMedic.Api.Features.AppointmentRecommendations.Commands.UpdateAppointmentRecommendation;
using SoulMedic.Api.Features.AppointmentRecommendations.Queries.GetAppointmentRecommendationByAppointmentId;
using SoulMedic.Api.Features.AppointmentRecommendations.Queries.GetAppointmentRecommendationById;
using SoulMedic.Api.Features.AppointmentRecommendations.Queries.GetAppointmentRecommendations;

namespace SoulMedic.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentRecommendationsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AppointmentRecommendationsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAppointmentRecommendations()
        {
            var result = await _mediator.Send(new GetAppointmentRecommendationsQuery());
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetAppointmentRecommendationById(int id)
        {
            var result = await _mediator.Send(new GetAppointmentRecommendationByIdQuery(id));

            if (result is null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpGet("by-appointment/{appointmentId:int}")]
        public async Task<IActionResult> GetAppointmentRecommendationByAppointmentId(int appointmentId)
        {
            var result = await _mediator.Send(new GetAppointmentRecommendationByAppointmentIdQuery(appointmentId));

            if (result is null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAppointmentRecommendation([FromBody] CreateAppointmentRecommendationCommand command)
        {
            var newId = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetAppointmentRecommendationById), new { id = newId }, newId);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAppointmentRecommendation(int id, [FromBody] UpdateAppointmentRecommendationCommand command)
        {
            command.Id = id;
            await _mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAppointmentRecommendation(int id)
        {
            await _mediator.Send(new DeleteAppointmentRecommendationCommand { Id = id });
            return NoContent();
        }
    }
}
