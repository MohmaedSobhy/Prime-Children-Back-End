using MediatR;
using Prime_Children.Core.Features.Parents.Queries.Response;
using Prime_Children.Core.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Parents.Queries.Models
{
   public class GetAllParentsByBranchId : IRequest<Response<List<ParentDto>>>
    {
        public int BranchId { get; set; }

        public string lang { get; set; }

        public GetAllParentsByBranchId(int branchId, string lang)
        {
            BranchId = branchId;
            this.lang = lang;
        }
    }
}
