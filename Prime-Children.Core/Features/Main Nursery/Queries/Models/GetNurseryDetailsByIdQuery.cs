using MediatR;
using Prime_Children.Core.Features.Main_Nursery.Queries.Response;
using Prime_Children.Core.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Main_Nursery.Queries
{
    public class GetNurseryDetailsByIdQuery : IRequest<Response<MainNurseryDetailsDTO>>
    {
        public int Id { get; set; }

        public GetNurseryDetailsByIdQuery(int id)
        {
            Id = id;
        }
    }
}
