using MediatR;
using Microsoft.AspNetCore.Mvc;
using SoulMedic.Api.Features.Services.Commands.CreateService;
using SoulMedic.Api.Features.Services.Commands.DeleteService;
using SoulMedic.Api.Features.Services.Commands.UpdateService;
using SoulMedic.Api.Features.Services.Queries.GetServiceById;
using SoulMedic.Api.Features.Services.Queries.GetServices;


namespace SoulMedic.Api.Controllers
{
  
    [ApiController]
    [Route("api/[controller]")]
    public class ServicesController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ServicesController(IMediator mediator)
        {
            _mediator = mediator;

        }

        [HttpGet]
        public async Task<IActionResult> GetServices()
        {
            var result = await _mediator.Send(new GetServicesQuery());
            return Ok(result);
        }

       
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetServiceById(int id)
        {
            var result = await _mediator.Send(new GetServiceByIdQuery(id));

            if (result is null)
                return NotFound();

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateService([FromBody] CreateServiceCommand command)
        {
            var newId = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetServiceById), new { id = newId }, newId);
        }

        
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateService(int id, [FromBody] UpdateServiceCommand command)
        {
            command.Id = id;
            await _mediator.Send(command);
            return NoContent();
        }

        
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteService(int id)
        {
            await _mediator.Send(new DeleteServiceCommand { Id = id });
            return NoContent();
        }
    }
}