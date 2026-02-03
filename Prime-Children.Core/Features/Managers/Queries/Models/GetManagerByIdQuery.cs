using MediatR;
using Prime_Children.Core.Features.Managers.Commands.Models;
using Prime_Children.Core.Features.Managers.Queries.Response;
using Prime_Children.Core.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Managers.Queries.Models
{
    public class GetManagerByIdQuery : IRequest<Response<ManagerDTO>>
    {
        public string Id { get; set; }
        public string Language { get; set; }

        public GetManagerByIdQuery( string id , string language)
        {
            Id = id;
            Language = language;
        }
    }
}
