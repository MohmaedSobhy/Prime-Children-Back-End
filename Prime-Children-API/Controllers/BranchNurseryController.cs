using MediatR;
using Microsoft.AspNetCore.Mvc;
using Prime_Children.Core.Features.Branch_Nursery.Commands.Models;
using Prime_Children.Core.Features.Branch_Nursery.Queries.Models;
using Prime_Children.Core.Features.Parents.Queries.Models;
using Prime_Children.Core.Features.UserDataEntry.Commands.Models;
using Prime_Children.Core.Response;

namespace Prime_Children_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BranchNurseryController : ControllerBase
    {

        private readonly IMediator _mediaotor;
        
        public BranchNurseryController(IMediator mediator)
        {
            _mediaotor = mediator;
        }

        [HttpPost()]
        public async Task<IActionResult> CreateBranchNursery(CreateBranchNurseryCommand branch)
        {
            var result = await _mediaotor.Send(branch);
            return this.ToActionResult(result);
        }

        [HttpGet("{language}/{id:int}")]
        public async Task<IActionResult> DeleteBranchNursery(string language,int id)
        {
            var result = await _mediaotor.Send(new GetBranchNurseryById(id,language));
            return this.ToActionResult(result); ;
        }

        [HttpGet("{language}/parents/{id:int}")]
        public async Task<IActionResult> GetAllParents(string language, int id)
        {
            var result = await _mediaotor.Send(new GetAllParentsByBranchId(id, language));
            return this.ToActionResult(result); ;
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteBranchNursery(int id)
        {
            var result = await _mediaotor.Send(new DeleteBranchNurseryCommand(id));
            return this.ToActionResult(result); ;
        }



    }
}
