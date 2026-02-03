using MediatR;
using Prime_Children.Core.Features.Students.Queries.Response;
using Prime_Children.Core.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Students.Queries.Models
{
    public class GetStudentDetailsQuery : IRequest<Response<StudentDetailsResponse>>
    {
        public int Id { get; set; }

        public GetStudentDetailsQuery(int Id) {
         this.Id = Id;
        }
    }
}
