using MediatR;
using Prime_Children.Core.Errors_Exception;
using Prime_Children.Core.Features.Head_Manager.Commands.Models;
using Prime_Children.Core.Features.Main_Nursery.Commands.Models;
using Prime_Children.Core.Response;
using Prime_Children.Data.Entity;
using Prime_Children.Services.Abstract;
using Prime_Children.Services.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Main_Nursery.Commands.Handler
{
    public class MainNurseryHandler : 
        IRequestHandler<CreateNurseryCommand, Response<NurseryDTO>>,
      IRequestHandler<DeleteNurseryCommand, Response<NurseryDTO>>
    {
      
        private readonly IMainNurseryServices nurseryService;

        public MainNurseryHandler(IMainNurseryServices nurseryService)
        {
            this.nurseryService = nurseryService;
        }

        public async Task<Response<NurseryDTO>> Handle(CreateNurseryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                MainNursery nursery = new MainNursery
                {
                    TitleEN = request.NurseryNameEn,
                    TitleAR = request.NurseryNameAr,
                    HeadManagerId = request.HeadManagerId
                };
                var result= await nurseryService.CreateNursery(nursery);
                return ResponseHandler.Created<NurseryDTO>(new NurseryDTO
                {
                    Name = request.NurseryNameEn,
                    Address = request.NurseryNameAr,
                    HeadManagerId = request.HeadManagerId,
                    Id= nursery.Id,

                });

            }
            catch(Exception ex)
            {
                return ResponseHandler.BadRequest<NurseryDTO>();
            }
        }

        public async Task<Response<NurseryDTO>> Handle(DeleteNurseryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var Nursery= await nurseryService.GetNurseryById(request.Id);
                var result=  await nurseryService.DeleteNursery(request.Id);
                NurseryDTO nurseryResult = new NurseryDTO
                {
                    Id = Nursery.Id,
                    Name = Nursery.TitleEN,
                    Address = Nursery.TitleAR,
                    HeadManagerId = Nursery.HeadManagerId
                };
                return ResponseHandler.Success(nurseryResult);
            }
            catch (Exception ex)
            {
                return ResponseHandler.BadRequest<NurseryDTO>(ex.Message);
            }
        }


    }
}
