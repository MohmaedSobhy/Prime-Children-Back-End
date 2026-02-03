using MediatR;
using Prime_Children.Core.Common.DTO;
using Prime_Children.Core.Features.Parents.Queries.Response;
using Prime_Children.Core.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Parents.Queries.Models
{
    public class GetParentByIdQuery : IRequest<Response<ParentDto>>
    {
        public string Id { get; set; }
        public string lang  { get; set; }


        public GetParentByIdQuery(string id, string lang)
        {
            Id = id;
            this.lang = lang;
        }

    }
}
