using MediatR;
using Microsoft.AspNetCore.Identity;
using Prime_Children.Core.Features.Accounts.Commands.Models;
using Prime_Children.Core.Response;
using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Accounts.Commands.Handler
{
    public class ChangePasswordHandler : IRequestHandler<ChangePasswordCommand, Response<bool>>
    {
        private readonly UserManager<Person> _userManager;

        public ChangePasswordHandler(UserManager<Person> userManager)
        {
            _userManager = userManager;
        }

        public async Task<Response<bool>> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
        {

            var user = await _userManager.FindByIdAsync(request.id!);
            if (user == null)
                return ResponseHandler.NotFound<bool>("User not found");

            var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);

            if (!result.Succeeded)
                return ResponseHandler.BadRequest<bool>("Password change failed", result.Errors.Select(e => e.Description).ToList());

            return ResponseHandler.Success(true, "Password updated successfully");
        }
    }
}
