using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Authentication.Commands.respone
{
    public class LoginResponse
    {
        public string token { get; set; }
        public string name { get; set; }

        public string role { get; set; }
        public string phone { get; set; }
        public string id { get; set; }

        public LoginResponse()
        {
            token = string.Empty;
            name = string.Empty;
            role = string.Empty;
            phone = string.Empty;
            id = string.Empty;
        }
       public LoginResponse(string token, string name, string role, string phone, string id)
        {
            this.token = token;
            this.name = name;
            this.role = role;
            this.phone = phone;
            this.id = id;
        }
    }
}
