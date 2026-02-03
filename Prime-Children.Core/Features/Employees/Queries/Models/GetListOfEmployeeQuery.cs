using MediatR;
using Prime_Children.Core.Common.DTO;
using Prime_Children.Core.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Employees.Queries.Models
{
    public class GetListOfEmployeeQuery : IRequest<Response<List<PersonDTO>>>
    {
        public string language;
        public GetListOfEmployeeQuery(string language) {
            this.language = language;
        }
    }
}
