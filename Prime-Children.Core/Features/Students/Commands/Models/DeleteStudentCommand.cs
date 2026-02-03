using MediatR;
using Prime_Children.Core.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Students.Commands.Models
{
    public class DeleteStudentCommand : IRequest<Response<DeleteStudentCommand>>
    {
        public int Id { get; set; }

        public DeleteStudentCommand(int id)
        {
            Id = id;
        }

    }
}
