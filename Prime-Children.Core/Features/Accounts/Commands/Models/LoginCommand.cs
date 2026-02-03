using MediatR;
using Prime_Children.Core.Features.Authentication.Commands.respone;
using Prime_Children.Core.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Authentication.Commands.Models
{
    public class LoginCommand : IRequest<Response<LoginResponse>>
    {
        public string phone { get; set; }
        public string password { get; set; }

        public LoginCommand(string phone, string password)
        {
            this.phone = phone;
            this.password = password;
        }
    }
}
