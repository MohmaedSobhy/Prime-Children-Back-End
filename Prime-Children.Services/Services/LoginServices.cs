using Azure.Core;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Prime_Children.Services.Abstract;
using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Services.Services
{
    public class LoginServices : ILoginServices
    {
        private readonly IJwtTokenRepository _jwtToken;
        private readonly UserManager<Person> _userManager;

        public LoginServices(IJwtTokenRepository jwtToken, UserManager<Person> userManager)
        {
            _jwtToken = jwtToken;
            _userManager = userManager;
        }

        public  async Task<(string Token, Person User)> Login(string phone,string password)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.PhoneNumber == phone || u.AdditionalPhoneNumber == phone);
            if (user == null)
            {
                throw new Exception("Invalid phone or password");
            }
        
            bool valid = await _userManager.CheckPasswordAsync(user, password);
            if (valid == false)
            {
                throw new Exception("Invalid phone or password");
            }
            var roles = await _userManager.GetRolesAsync(user);
            var token = _jwtToken.GenerateToken(user, roles[0]);
            return (token:token,user);
        }
    }
}
