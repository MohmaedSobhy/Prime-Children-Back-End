using MediatR;
using Prime_Children.Core.Response;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Prime_Children.Core.Features.Head_Manager.Commands.Models
{
    public class DeleteHeadManagerCommand : IRequest<Response<DeleteHeadManagerCommand>>
    {
        
        public string HeadManagerId { get; set; } = string.Empty;

       public  DeleteHeadManagerCommand(string Id)
        {
            HeadManagerId = Id;
        }
    }
}
