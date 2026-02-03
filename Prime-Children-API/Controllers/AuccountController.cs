using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Prime_Children.Core.Features.Accounts.Commands.Models;
using Prime_Children.Core.Features.Attendances.Command.Model;
using Prime_Children.Core.Features.Authentication.Commands.Models;
using Prime_Children.Core.Response;
using Prime_Children.Data.Entity;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Prime_Children_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AttendancesController : ControllerBase
    {
        private readonly IMediator _mediaotor;
       public AttendancesController(IMediator mediator)
        {
            _mediaotor = mediator;
        }


        [HttpPost("Student")]
        public async Task<IActionResult> CreateAttendancesForStudent(CreateAttendancesForStudentCommand student)
        {
            var result = await _mediaotor.Send(student);
            return this.ToActionResult(result);

        }

        [HttpPost("Teacher")]
        public async Task<IActionResult> CreateAttendancesForTeacher(CreateAttendancesForTeacherCommand student)
        {
            var result = await _mediaotor.Send(student);
            return this.ToActionResult(result);

        }



    }
}
