using MediatR;
using Microsoft.AspNetCore.Mvc;
using Prime_Children.Core.Features.Head_Manager.Commands.Models;
using Prime_Children.Core.Features.Head_Manager.Queries.Models;
using Prime_Children.Core.Features.Students.Queries.Models;
using Prime_Children.Core.Response;

namespace Prime_Children_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HeadManagerController : ControllerBase
    {
        private readonly IMediator _mediaotor;
        
        public HeadManagerController(IMediator mediator)
        {
            _mediaotor = mediator;
        }

        [HttpPost()]
        public async Task<IActionResult> CreateHeadManager(CreateHeadManagerCommand headManager)
        {
            var result= await _mediaotor.Send(headManager);
            return this.ToActionResult(result); ;
        }

        [HttpGet("{language:alpha}/{id}")]
        public async Task<IActionResult> Get(string id,string language)
        {
           
            var result = await _mediaotor.Send(new GetHeadManagerByIdQuery(id,language:language));
            return this.ToActionResult(result); ;
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var result = await _mediaotor.Send(new DeleteHeadManagerCommand(id));
            return this.ToActionResult(result); ;
        }

        [HttpGet("{language:alpha}/All")]
        public async Task<IActionResult> GetAll(string language)
        {
            var result = await _mediaotor.Send(new GetListOfHeadManagerQuery(language));
            return this.ToActionResult(result); ;
        }
    }
}
