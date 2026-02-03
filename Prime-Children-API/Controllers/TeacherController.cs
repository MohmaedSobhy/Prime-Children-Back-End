using MediatR;
using Microsoft.AspNetCore.Mvc;
using Prime_Children.Core.Features.Teachers.Commands.Models;
using Prime_Children.Core.Features.Teachers.Queries.Models;
using Prime_Children.Core.Response;
using Prime_Children.Data.Entity;
using Prime_Children_Data.Entity;

namespace Prime_Children_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TeacherController : ControllerBase
    {
        private readonly IMediator _mediaotor;
        public TeacherController(IMediator mediator)
        {
            _mediaotor = mediator;
        }


        [HttpPost()]
        public async Task<IActionResult>  CreateTeacher(CreateTeacherCommand teacher  )
        {
            var result = await _mediaotor.Send(teacher);
            return this.ToActionResult(result);
        }

        [HttpPost("many")]
        public async Task<IActionResult> CreateTeacher(List<CreateTeacherCommand> teachers)
        {
            var results = new List<object>();
            foreach (var parent in teachers)
            {
                var result = await _mediaotor.Send(parent);
                results.Add(result);
            }
            return Ok(results);
        }

        [HttpGet("{language:alpha}/{id}")]
        public async Task<IActionResult> GetTeacherById(string language , string id)
        {
            var result = await _mediaotor.Send(new GetTeacherByIdQuery(language,id));
            return this.ToActionResult(result);
        }

        [HttpGet("{language:alpha}/BranchNursery/{id:int}")]
        public async Task<IActionResult> GetAllTeacherByBranchNurseryId(string language,int id)
        {
            var result = await _mediaotor.Send(new GetAllTeacherByBranchNurseryId(id,language));
            return this.ToActionResult(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTeacher(string id)
        {
            var result = await _mediaotor.Send(new DeleteTeacherCommand(id));
            return this.ToActionResult(result);
        }

    }
}
