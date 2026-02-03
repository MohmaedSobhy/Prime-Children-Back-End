using MediatR;
using Prime_Children.Core.Features.NurseryBranch.Response;
using Prime_Children.Core.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Branch_Nursery.Commands.Models
{
    public class DeleteBranchNurseryCommand : IRequest<Response<BranchNurseryDTO>>
    {
        public int BranchId { get; set; }
        
        public DeleteBranchNurseryCommand(int branchId)
        {
            BranchId = branchId;
        }
    }
}
