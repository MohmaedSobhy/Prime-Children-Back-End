using MediatR;
using Microsoft.AspNetCore.Mvc;
using Prime_Children.Core.Features.Students.Commands.Models;
using Prime_Children.Core.Features.Students.Queries.Models;
using Prime_Children.Core.Response;


namespace Prime_Children_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class StudnetController : ControllerBase
    {
        private readonly IMediator _mediaotor;

        public StudnetController(IMediator mediator)
        {
            _mediaotor = mediator;
        }

        [HttpPost()]
        public async Task<IActionResult> CreateStudent(CreateStudentCommand student)
        {
            var result = await _mediaotor.Send(student);
            return this.ToActionResult(result);
        }

        [HttpDelete()]
        public async Task<IActionResult> DeleteParent(DeleteStudentCommand student)
        {
            var result = await _mediaotor.Send(student);
            return this.ToActionResult(result);
        }

        [HttpGet("{lang:alpha}/{id}")]
        public async Task<IActionResult> GetAllStudentyByParentId(string lang,string id)
        {
            var result = await _mediaotor.Send(new GetAllStudentsByParentIdQuery(id,lang));
            return this.ToActionResult(result);
        }

        [HttpGet("ByBranch/{lang:alpha}/{id:int}")]
        public async Task<IActionResult> GetAllStudentsByBranchId(string lang, int id)
        {
            var result = await _mediaotor.Send(new GetAllStudentsByBranchIdQuery(id, lang));
            return this.ToActionResult(result);
        }


        [HttpGet("OutRoom/{lang:alpha}/{id:int}")]
        public async Task<IActionResult> GetAllStudentsNotAssignToRoom(string lang, int id)
        {
            var result = await _mediaotor.Send(new GetAllStudentsNotAssignToRoomQuery(id, lang));
            return this.ToActionResult(result);
        }

        [HttpGet("MainNursery/{lang:alpha}/{id:int}")]
        public async Task<IActionResult> GetAllStudentsInMainNursery(string lang, int id)
        {
            var result = await _mediaotor.Send(new GetAllStudentsByMainNurseryQuery(id, lang));
            return this.ToActionResult(result);
        }

    }
}
