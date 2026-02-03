using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Services.Abstract
{
    public interface ILoginServices 
    {
        public Task<(string Token, Person User)> Login(string phone,string password);
    }
}
