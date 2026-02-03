using MediatR;
using Prime_Children.Core.Features.Branch_Nursery.Commands.Models;
using Prime_Children.Core.Features.NurseryBranch.Response;
using Prime_Children.Core.Response;
using Prime_Children.Data.Entity;
using Prime_Children.Services.Abstract;

namespace Prime_Children.Core.Features.Branch_Nursery.Commands.Handler
{
    public class BranchNurseryHandler : 
        IRequestHandler<CreateBranchNurseryCommand, Response<BranchNurseryDTO>>,
         IRequestHandler<DeleteBranchNurseryCommand, Response<BranchNurseryDTO>>
    {
        private readonly IBranchNurseryServices branchServices;

        public BranchNurseryHandler(IBranchNurseryServices branchServices)
        {
            this.branchServices = branchServices;
        }

        public async Task<Response<BranchNurseryDTO>> Handle(CreateBranchNurseryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                BranchNursery branch = new BranchNursery
                {
                    AddressAR = request.AddressAR,
                    AddressEn = request.AddressEn,
                    ManagerId = request.ManagerId,
                    MainNurseryId = request.NurseryId
                };
                await branchServices.CreateBranchNursery(branch);
                BranchNurseryDTO branchDto = BranchNurseryDTO.FromEntity(branch,"en");
                return ResponseHandler.Created(branchDto);
            }
            catch (Exception ex)
            {
                return ResponseHandler.BadRequest<BranchNurseryDTO>(ex.Message);
            }
        }

        public async Task<Response<BranchNurseryDTO>> Handle(DeleteBranchNurseryCommand request, CancellationToken cancellationToken)
        {
            try
            {
               
               BranchNursery branch=   await branchServices.DeleteBranch(request.BranchId);
                BranchNurseryDTO branchDto = BranchNurseryDTO.FromEntity(branch, "en");
                return ResponseHandler.Created(branchDto);
            }
            catch (Exception ex)
            {
                return ResponseHandler.BadRequest<BranchNurseryDTO>(ex.Message);
            }
        }
    }
}
