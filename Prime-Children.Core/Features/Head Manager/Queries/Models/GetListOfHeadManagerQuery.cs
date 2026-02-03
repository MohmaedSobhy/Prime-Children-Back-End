using MediatR;
using Prime_Children.Core.Common.DTO;
using Prime_Children.Core.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Head_Manager.Queries.Models
{
   public  class GetListOfHeadManagerQuery : IRequest<Response<List<PersonDTO>>>
    {
        public string language;
        public GetListOfHeadManagerQuery( string language)
        {
            this.language = language;
        }
    }
}
