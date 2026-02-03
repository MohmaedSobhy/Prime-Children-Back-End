using MediatR;
using Prime_Children.Core.Common.DTO;
using Prime_Children.Core.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Employees.Queries.Models
{
    public class GetEmployeeByIdQuery : IRequest<Response<PersonDTO>>
    {
        public string Id { get; set; }
        public string Language { get; set; }
        public GetEmployeeByIdQuery(string id, string language)
        {
            Id = id;
            Language = language;
        }
    }
}
