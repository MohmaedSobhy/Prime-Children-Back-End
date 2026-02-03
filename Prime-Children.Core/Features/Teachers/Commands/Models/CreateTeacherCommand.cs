using MediatR;
using Prime_Children.Core.Common.DTO;
using Prime_Children.Core.Response;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Prime_Children.Core.Features.Teachers.Commands.Models
{
    public class CreateTeacherCommand : CreatePersonCommand, IRequest<Response<CreatePersonResponse>>
    {
        public int BranchId { get; set; }
    }
}
