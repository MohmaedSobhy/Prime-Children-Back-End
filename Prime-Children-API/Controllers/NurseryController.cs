using MediatR;
using Microsoft.AspNetCore.Mvc;
using Prime_Children.Core.Features.Main_Nursery.Commands.Models;
using Prime_Children.Core.Features.Main_Nursery.Queries;
using Prime_Children.Core.Features.Main_Nursery.Queries.Models;
using Prime_Children.Core.Response;


namespace Prime_Children_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class NurseryController : ControllerBase
    {
        private readonly IMediator _mediaotor;
        public NurseryController(IMediator mediator)
        {
            _mediaotor = mediator;
        }

        [HttpPost()]
        public async Task<IActionResult> CreateNursery(CreateNurseryCommand nursery)
        {
            var result = await _mediaotor.Send(nursery);
            return this.ToActionResult(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetNursery(int id)
        {
            var result = await _mediaotor.Send(new GetNurseryDetailsByIdQuery(id));
            return this.ToActionResult(result); ;
        }

        [HttpGet("Manager/{managerId}")]
        public async Task<IActionResult> GetNurseryDetailsByManagerId(string managerId)
        {
            var result = await _mediaotor.Send(new GetAllNurseryDetailsByHeadManagerId(managerId));
            return this.ToActionResult(result); ;
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNursery(int  id)
        {
            var result = await _mediaotor.Send(new DeleteNurseryCommand(id));
            return this.ToActionResult(result); ;
        }

        




    }
}
