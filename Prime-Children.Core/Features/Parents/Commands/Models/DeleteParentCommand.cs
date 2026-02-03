using MediatR;
using Prime_Children.Core.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Parents.Commands.Models
{
    public class DeleteParentCommand : IRequest<Response<DeleteParentCommand>>
    {
        public string Id { get; set; }

        public DeleteParentCommand(string id)
        {
            Id = id;
        }
    }
}
