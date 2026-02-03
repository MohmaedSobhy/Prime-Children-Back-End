using MediatR;
using Prime_Children.Core.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Managers.Commands.Models
{
    public  class DeleteManagerCommand : IRequest<Response<DeleteManagerCommand>>
    {
        public string Id { get; set; }

        public DeleteManagerCommand(string id)
        {
            Id = id;
        }
    }
}
