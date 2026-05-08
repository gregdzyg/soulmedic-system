using MediatR;
using Microsoft.AspNetCore.Mvc;
using SoulMedic.Api.Features.Patients.Commands.CreatePatient;
using SoulMedic.Api.Features.Patients.Commands.DeletePatient;
using SoulMedic.Api.Features.Patients.Commands.UpdatePatient;
using SoulMedic.Api.Features.Appointments.Queries.GetAppointmentsForPatient;
using SoulMedic.Api.Features.Patients.Queries.GetPatientById;
using SoulMedic.Api.Features.Patients.Queries.GetPatients;

namespace SoulMedic.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PatientsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetPatients()
        {
            var result = await _mediator.Send(new GetPatientsQuery());
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetPatientById(int id)
        {
            var result = await _mediator.Send(new GetPatientByIdQuery(id));

            if (result is null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet("{id:int}/appointments/upcoming")]
        public async Task<IActionResult> GetUpcomingAppointmentsByPatientId(int id)
        {
            var result = await _mediator.Send(new GetUpcomingAppointmentsForPatientQuery { PatientId = id});
            if(result  is null) return NotFound();
            return Ok(result);
        }

        [HttpGet("{id:int}/appointments")]
        public async Task<IActionResult> GetAppointmentsByPatientId(int id)
        {
            var result = await _mediator.Send(new GetAppointmentsForPatientQuery { PatientId = id });
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePatient([FromBody] CreatePatientCommand command)
        {
            var newId = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetPatientById), new { id = newId }, newId);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdatePatient(int id, [FromBody] UpdatePatientCommand command)
        {
            command.Id = id;
            await _mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeletePatient(int id)
        {
            await _mediator.Send(new DeletePatientCommand { Id = id });
            return NoContent();
        }
    }
}
