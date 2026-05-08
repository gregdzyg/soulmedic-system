using MediatR;
using Microsoft.AspNetCore.Mvc;
using SoulMedic.Api.Domain.Enums;
using SoulMedic.Api.Features.Appointments.Commands.CancelAppointment;
using SoulMedic.Api.Features.Appointments.Commands.CompleteAppointment;
using SoulMedic.Api.Features.Appointments.Commands.CreateAppointmentCommand;
using SoulMedic.Api.Features.Appointments.Queries.GetAppointmentById;
using SoulMedic.Api.Features.Appointments.Queries.GetAppointments;
using SoulMedic.Api.Features.Appointments.Queries.GetUpcomingAppointmentsForSpecialist;

namespace SoulMedic.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AppointmentsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAppointments(
            [FromQuery] AppointmentStatus? status)
        {
            var result = await _mediator.Send(new GetAppointmentsQuery
            {
                Status = status
            });

            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetAppointmentById(int id)
        {
            var result = await _mediator.Send(
                new GetAppointmentByIdQuery(id));

            if (result is null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpGet("specialist/{specialistId:int}/upcoming")]
        public async Task<IActionResult> GetUpcomingAppointmentsForSpecialist(int specialistId)
        {
            var result = await _mediator.Send(
                new GetUpcomingAppointmentsForSpecialistQuery
                {
                    SpecialistId = specialistId
                });

            return Ok(result);
        }


        [HttpPost]
        public async Task<IActionResult> CreateAppointment(
            [FromBody] CreateAppointmentCommand command)
        {
            var appointmentId = await _mediator.Send(command);

            return CreatedAtAction(
                nameof(GetAppointmentById),
                new { id = appointmentId },
                appointmentId);
        }

        [HttpPatch("{id:int}/cancel")]
        public async Task<IActionResult> CancelAppointment(int id)
        {
            await _mediator.Send(
                new CancelAppointmentCommand(id));

            return NoContent();
        }

        [HttpPatch("{id:int}/complete")]
        public async Task<IActionResult> CompleteAppointment(int id)
        {
            await _mediator.Send(
                new CompleteAppointmentCommand(id));

            return NoContent();
        }
    }
}
