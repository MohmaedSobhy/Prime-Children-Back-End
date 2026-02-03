using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Services.Abstract
{
    public interface IJwtTokenRepository
    {
        public string GenerateToken(Person user, string role);
    }
}
