
using MediatR;
using Prime_Children.Core.Features.Teachers.Response;
using Prime_Children.Core.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Teachers.Commands.Models
{
    public class DeleteTeacherCommand : IRequest<Response<DeleteTeacherCommand>>
    {
        public string Id { get; set; }

        public DeleteTeacherCommand(string id)
        {
            Id = id;
        }
    }
}
