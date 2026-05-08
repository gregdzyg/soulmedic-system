using MediatR;
using Microsoft.AspNetCore.Mvc;
using SoulMedic.Api.Features.SpecialistServices.Commands.CreateSpecialistService;
using SoulMedic.Api.Features.SpecialistServices.Commands.DeleteSpecialistService;
using SoulMedic.Api.Features.SpecialistServices.Commands.UpdateSpecialistService;
using SoulMedic.Api.Features.SpecialistServices.Queries.GetOffersByService;
using SoulMedic.Api.Features.SpecialistServices.Queries.GetOffersBySpecialist;
using SoulMedic.Api.Features.SpecialistServices.Queries.GetSpecialistServiceById;
using SoulMedic.Api.Features.SpecialistServices.Queries.GetSpecialistServices;

namespace SoulMedic.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SpecialistServicesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SpecialistServicesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetSpecialistServices()
        {
            var result = await _mediator.Send(new GetSpecialistServicesQuery());
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetSpecialistServiceById(int id)
        {
            var result = await _mediator.Send(new GetSpecialistServiceByIdQuery(id));

            if (result is null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet("by-service/{serviceId:int}")]
        public async Task<IActionResult> GetOffersByServiceId(int serviceId, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetOffersByServiceQuery { ServiceId = serviceId }, cancellationToken);
            return Ok(result);
        }

        [HttpGet("by-specialist/{specialistId:int}")]
        public async Task<IActionResult> GetOffersBySpecialistId(int specialistId, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetOffersBySpecialistQuery { SpecialistId = specialistId }, cancellationToken);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateSpecialistService([FromBody] CreateSpecialistServiceCommand command)
        {
            var newId = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetSpecialistServiceById), new { id = newId }, newId);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateSpecialistService(int id, [FromBody] UpdateSpecialistServiceCommand command)
        {
            command.Id = id;
            await _mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteSpecialistService(int id)
        {
            await _mediator.Send(new DeleteSpecialistServiceCommand { Id = id });
            return NoContent();
        }
    }
}
