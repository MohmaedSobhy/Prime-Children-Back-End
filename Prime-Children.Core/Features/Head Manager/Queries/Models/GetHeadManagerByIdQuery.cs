using MediatR;
using Prime_Children.Core.Common.DTO;
using Prime_Children.Core.Response;
using Prime_Children.Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Head_Manager.Queries.Models
{
    public class GetHeadManagerByIdQuery : IRequest<Response<PersonDTO>>
    {
        public string Id { get; set; }
        public string Language { get; set; }
        public GetHeadManagerByIdQuery(string id, string language)
        {
            Id = id;
            Language = language;
        }
    }
}
