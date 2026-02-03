using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Prime_Children.Core.Common.DTO;
using Prime_Children.Core.Features.Authentication.Commands.Models;
using Prime_Children.Core.Features.Authentication.Commands.respone;
using Prime_Children.Core.Response;
using Prime_Children.Services.Abstract;
using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Authentication.Commands.Handler
{
    public class LoginHandler :
        IRequestHandler<LoginCommand, Response<LoginResponse>>
    {
        private readonly ILoginServices loginServices;
        private readonly UserManager<Person> _userManager;

        public LoginHandler(ILoginServices loginServices, UserManager<Person> userManager)
        {
            this.loginServices = loginServices;
            _userManager = userManager;
        }

        public async Task<Response<LoginResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            try
            {

                var result= await loginServices.Login(request.phone, request.password);
                var roles = await _userManager.GetRolesAsync(result.User);
                LoginResponse loginResponse = new LoginResponse(
                    token: result.Token,
                    name: result.User.NameEn,
                    id:result.User.Id,
                    phone: request.phone,
                    role: roles[0]
                    );
                return ResponseHandler.Success(loginResponse);

            }
            catch (Exception ex) {
                return ResponseHandler.BadRequest<LoginResponse>(ex.Message);
            }
        }
    }
}
