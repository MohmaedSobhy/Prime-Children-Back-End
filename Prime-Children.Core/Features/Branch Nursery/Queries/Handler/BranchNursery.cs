using MediatR;
using Prime_Children.Core.Features.Branch_Nursery.Queries.Models;
using Prime_Children.Core.Features.NurseryBranch.Response;
using Prime_Children.Core.Response;
using Prime_Children.Services.Abstract;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Branch_Nursery.Queries.Handler
{
    public class BranchNursery : IRequestHandler<GetBranchNurseryById, Response<BranchNurseryDTO>>
    {
        private readonly IBranchNurseryServices branchServices;

        public BranchNursery(IBranchNurseryServices branchServices)
        {
            this.branchServices = branchServices;
        }

        public async Task<Response<BranchNurseryDTO>> Handle(GetBranchNurseryById request, CancellationToken cancellationToken)
        {
            try
            {
               var branch=  await branchServices.GetBranchNurseryById(request.BranchId);
                BranchNurseryDTO branchDto = BranchNurseryDTO.FromEntity(branch, request.Language);
                return ResponseHandler.Success<BranchNurseryDTO>(branchDto);
            }
            catch(Exception ex)
            {
                return ResponseHandler.BadRequest<BranchNurseryDTO>(ex.Message);
            }
        }
    }
}
