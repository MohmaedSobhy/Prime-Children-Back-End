using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Prime_Children.Core.Features.Accounts.Commands.Models;
using Prime_Children.Core.Features.Authentication.Commands.Models;
using Prime_Children.Core.Response;
using Prime_Children.Data.Entity;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Prime_Children_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly IMediator _mediaotor;
       public AccountController(IMediator mediator)
        {
            _mediaotor = mediator;
        }


        [HttpPost]
        public async Task<IActionResult> Login(LoginCommand authCommand)
        {
            var result = await _mediaotor.Send(authCommand);
            return this.ToActionResult(result);

        }

        [HttpPost("update")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> UpdatePassword(ChangePasswordCommand authCommand)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            authCommand.id = userIdClaim?.Value;
            if (userIdClaim == null)
                return Unauthorized("User ID claim not found in token.");
            var result = await _mediaotor.Send(authCommand);
            return this.ToActionResult(result);

        }

    }
}
