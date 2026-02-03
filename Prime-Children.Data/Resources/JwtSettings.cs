using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Data.Resources
{
    public class JwtSettings
    {
        public string Secret { get; init; } = null!;
        public string Issuer { get; init; } = null!;
        public string Audience { get; init; } = null!;
        public int ExpiryDays { get; init; }
    }
}
