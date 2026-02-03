using MediatR;
using Prime_Children.Core.Features.NurseryBranch.Response;
using Prime_Children.Core.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Branch_Nursery.Queries.Models
{
    public class GetBranchNurseryById : IRequest<Response<BranchNurseryDTO>>
    {
        public int BranchId { get; set; }
        public string Language { get; set; }
        public GetBranchNurseryById(int branchId, string language)
        {
            BranchId = branchId;
            this.Language = language;
        }
    }
}
