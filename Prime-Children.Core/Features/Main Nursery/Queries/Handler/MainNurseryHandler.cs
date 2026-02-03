using MediatR;
using Prime_Children.Core.Common.DTO;
using Prime_Children.Core.Features.Main_Nursery.Commands;
using Prime_Children.Core.Features.Main_Nursery.Queries.Models;
using Prime_Children.Core.Features.Main_Nursery.Queries.Response;
using Prime_Children.Core.Features.NurseryBranch.Response;
using Prime_Children.Core.Response;
using Prime_Children.Data.Entity;
using Prime_Children.Services.Abstract;
using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Main_Nursery.Queries.Handler
{
    public class MainNurseryHandler :
        IRequestHandler<GetNurseryDetailsByIdQuery, Response<MainNurseryDetailsDTO>>,
        IRequestHandler<GetAllNurseryDetailsByHeadManagerId, Response<MainNurseryDetailsDTO>>
    {

        private readonly IMainNurseryServices nurseryServices;
        private readonly IHeadManagerServices headManagerServices;

        public MainNurseryHandler(IMainNurseryServices nurseryServices,
            IHeadManagerServices headManagerServices)
        {
            this.nurseryServices = nurseryServices;
            this.headManagerServices = headManagerServices;
        }
        public async Task<Response<MainNurseryDetailsDTO>> Handle(GetNurseryDetailsByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                MainNurseryDetailsDTO mainNurseryDto =new MainNurseryDetailsDTO();
                MainNursery mainNursery= await nurseryServices.GetNurseryById(request.Id);
                Person person = await headManagerServices.GetHeadManager(mainNursery.HeadManagerId);
                mainNurseryDto.TitleEN=mainNursery.TitleEN;
                mainNurseryDto.TitleAR=mainNursery.TitleAR;
                mainNurseryDto.numberOfBranches=mainNursery.Branches.Count;
                mainNurseryDto.branches = mainNursery.Branches?
                                                   .Select(b => BranchNurseryDTO.FromEntity(b, "en"))
                                                   .ToList() ?? new List<BranchNurseryDTO>();
                mainNurseryDto.Id=mainNursery.Id;
                mainNurseryDto.HeadManager = PersonDTO.MapFromEntity(person,"en");


                return  ResponseHandler.Success(mainNurseryDto);
            }
            catch (Exception ex)
            {
                return  ResponseHandler.BadRequest<MainNurseryDetailsDTO>(ex.Message);
            }
        }

        public async Task<Response<MainNurseryDetailsDTO>> Handle(GetAllNurseryDetailsByHeadManagerId request, CancellationToken cancellationToken)
        {
            try
            {
                MainNurseryDetailsDTO mainNurseryDto = new MainNurseryDetailsDTO();
                Person person = await headManagerServices.GetHeadManager(request.HeadManagerId);
                MainNursery mainNursery = await nurseryServices.GetNurseryByHeadManagerId(request.HeadManagerId);
                mainNurseryDto.numberOfBranches = mainNursery.Branches.Count;
                mainNurseryDto.branches = mainNursery.Branches?
                                                    .Select(b => BranchNurseryDTO.FromEntity(b, "en"))
                                                    .ToList() ?? new List<BranchNurseryDTO>();
                mainNurseryDto.TitleEN = mainNursery.TitleEN;
                mainNurseryDto.TitleAR = mainNursery.TitleAR; 
                mainNurseryDto.Id = 1;
                mainNurseryDto.HeadManager = PersonDTO.MapFromEntity(person, "en");

                return ResponseHandler.Success(mainNurseryDto);
            }
            catch (Exception ex)
            {
                return ResponseHandler.BadRequest<MainNurseryDetailsDTO>(ex.Message);
            }
        }
    }
}
