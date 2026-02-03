using MediatR;
using Prime_Children.Core.Features.Main_Nursery.Queries.Response;
using Prime_Children.Core.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Main_Nursery.Queries.Models
{
    public class GetAllNurseryDetailsByHeadManagerId : IRequest<Response<MainNurseryDetailsDTO>>
    {
        public string HeadManagerId { get; set; }

        public GetAllNurseryDetailsByHeadManagerId(string headManagerId)
        {
            HeadManagerId = headManagerId;
        }
    }
}
