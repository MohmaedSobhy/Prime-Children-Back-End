using MediatR;
using Prime_Children.Core.Common.DTO;
using Prime_Children.Core.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Parents.Commands.Models
{
    public class CreateParentsCommand : CreatePersonCommand,IRequest<Response<CreatePersonResponse>>
    {
        public int BranchId { get; set; }

     
    }
}
