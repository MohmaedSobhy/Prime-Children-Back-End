using MediatR;
using Microsoft.AspNetCore.Mvc;
using Prime_Children.Core.Features.Rooms.Commands.Model;
using Prime_Children.Core.Features.Rooms.Queries.Model;
using Prime_Children.Core.Response;

namespace Prime_Children_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RoomController : ControllerBase
    {
        private readonly IMediator _mediaotor;
       public RoomController(IMediator mediator)
        {
            _mediaotor = mediator;
        }


        [HttpPost()]
        public async Task<IActionResult> CreateRoom(CreateRoomCommand room)
        {
            var result = await _mediaotor.Send(room);
            return this.ToActionResult(result);
        }

        [HttpPost("AddStudent")]
        public async Task<IActionResult> AddStudentToRoom(AddStudentToRoomCommand room)
        {
            var result = await _mediaotor.Send(room);
            return this.ToActionResult(result);
        }

        [HttpGet("{lang:alpha}/{id:int}")]
        public async Task<IActionResult> GetAllStudentsInRoom(string lang, int id)
        {
            var result = await _mediaotor.Send(new GetAllStudentsInRoomQuery(id, lang));
            return this.ToActionResult(result);
        }

        [HttpGet("Branch/{lang:alpha}/{id:int}")]
        public async Task<IActionResult> GetAllRoominBranch(string lang, int id)
        {
            var result = await _mediaotor.Send(new GetAllRoomByBranchIdQuery(id, lang));
            return this.ToActionResult(result);
        }

        [HttpDelete()]
        public async Task<IActionResult> DeleteRoom(DeleteRoomCommand room)
        {
            var result = await _mediaotor.Send(room);
            return this.ToActionResult(result);
        }

    }
}
