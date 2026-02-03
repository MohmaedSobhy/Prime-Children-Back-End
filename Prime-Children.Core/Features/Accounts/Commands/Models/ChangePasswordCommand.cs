using MediatR;
using Prime_Children.Core.Response;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Prime_Children.Core.Features.Accounts.Commands.Models
{
    public class ChangePasswordCommand : IRequest<Response<bool>>
    {
        
        [Required]
        public string CurrentPassword { get; set; } = null!;

        [Required]
        public string NewPassword { get; set; } = null!;

        
        public string? id { get; set; } = null!;
    }
}
