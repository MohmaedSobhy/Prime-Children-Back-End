using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Common.Language
{
    public static class LanguageCode
    {
        public const string Arabic = "ar";
        public const string English = "en";

        public static bool IsArabic(string code)
        {
            return code == Arabic;
        }
    }
}
