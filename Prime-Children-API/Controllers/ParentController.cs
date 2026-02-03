using MediatR;
using Microsoft.AspNetCore.Mvc;
using Prime_Children.Core.Features.Parents.Commands.Models;
using Prime_Children.Core.Features.Parents.Queries.Models;
using Prime_Children.Core.Features.Teachers.Commands.Models;
using Prime_Children.Core.Response;
using Prime_Children.Data.Entity;

namespace Prime_Children_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ParentController : ControllerBase
    {
        private readonly IMediator _mediaotor;

        public ParentController(IMediator mediator)
        {
            _mediaotor = mediator;
        }


        [HttpPost()]
        public async Task<IActionResult> CreateParent(CreateParentsCommand teacher)
        {
            var result = await _mediaotor.Send(teacher);
            return this.ToActionResult(result); 
        }

        [HttpPost("Many")]
        public async Task<IActionResult> ListOfParents(List<CreateParentsCommand> parents)
        {
            var results = new List<object>();
            foreach (var parent in parents)
            {
                var result = await _mediaotor.Send(parent);
                results.Add(result);
            }
            return Ok(results);
        }



        [HttpGet("{language}/{id}")]
        public async Task<IActionResult> GetParent(string language,string id)
        {
            var result = await _mediaotor.Send(new GetParentByIdQuery(id,language));
            return this.ToActionResult(result); ;
        }

        [HttpDelete()]
        public async Task<IActionResult> DeleteParent(DeleteParentCommand parent)
        {
            var result = await _mediaotor.Send(parent);
            return this.ToActionResult(result);
        }

    }
}
