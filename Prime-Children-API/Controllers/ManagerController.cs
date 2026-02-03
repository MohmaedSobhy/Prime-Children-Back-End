using MediatR;
using Microsoft.AspNetCore.Mvc;
using Prime_Children.Core.Features.Managers.Commands.Models;
using Prime_Children.Core.Features.Managers.Queries.Models;
using Prime_Children.Core.Features.Teachers.Commands.Models;
using Prime_Children.Core.Response;

namespace Prime_Children_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ManagerController : ControllerBase
    {

        private readonly IMediator _mediaotor;

        public ManagerController(IMediator mediator)
        {
            _mediaotor = mediator;
        }

        [HttpPost()]
        public async Task<IActionResult> CreateManager(CreateManagerCommand manager)
        {
            var result = await _mediaotor.Send(manager);
            return this.ToActionResult(result); ;
        }

        [HttpGet("{language:alpha}/{id}")]
        public async Task<IActionResult> GetManagerById(string language , string id)
        {
            var result = await _mediaotor.Send(new GetManagerByIdQuery(language:language,id:id));
            return this.ToActionResult(result); ;
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteManager(string id)
        {
            var result = await _mediaotor.Send(new DeleteManagerCommand(id));
            return this.ToActionResult(result); ;
        }
    }
}
