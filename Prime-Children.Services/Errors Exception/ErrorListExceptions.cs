using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Errors_Exception
{
    public class ErrorListExceptions : Exception
    {
        public List<string> Errors { get; }

        public ErrorListExceptions(List<string> errors) : base("One or more identity errors occurred.")
        {
            Errors = errors;
        }

        // Overload for a single error message
        public ErrorListExceptions(string error) : base(error)
        {
            Errors = new List<string> { error };
        }
    }
}
