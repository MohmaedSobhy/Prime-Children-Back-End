using MediatR;
using Prime_Children.Core.Features.Teachers.Response;
using Prime_Children.Core.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Teachers.Queries.Models
{
    public class GetTeacherByIdQuery : IRequest<Response<TeacherDTO>>
    {
        public string Language { get; set; }
        public string TeacherId { get; set; }

        public GetTeacherByIdQuery(string language, string teacherId)
        {
            Language = language;
            TeacherId = teacherId;
        }
    }
}
