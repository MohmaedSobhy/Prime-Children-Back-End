
using MediatR;
using Microsoft.AspNetCore.Identity;
using Prime_Children.Core.Common.DTO;
using Prime_Children.Core.Errors_Exception;
using Prime_Children.Core.Features.Head_Manager.Commands.Models;
using Prime_Children.Core.Response;
using Prime_Children.Data.Entity;
using Prime_Children.Services.Abstract;
using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Head_Manager.Commands.Handler
{
    public class HeadManagerCommandHandler : 
        IRequestHandler<CreateHeadManagerCommand,Response<CreatePersonResponse>>,
        IRequestHandler<DeleteHeadManagerCommand,Response<DeleteHeadManagerCommand>>
    {
        private readonly IHeadManagerServices headManagerServices;
      
        
        public HeadManagerCommandHandler(IHeadManagerServices headManagerServices)
        {
            this.headManagerServices = headManagerServices;
        }

        public async Task<Response<CreatePersonResponse>> Handle(CreateHeadManagerCommand request, CancellationToken cancellationToken)
        {

            var headManager = new HeadManager
            {
                UserName = request.PhoneNumber, 
                PhoneNumber = request.PhoneNumber,
                NameAr = request.FullNameAr,
                NameEn = request.FullNameEN,
                AddressAR = request.AddressAr,
                AddressEN = request.AddressEn,
                AdditionalPhoneNumber = request.SecondPhoneNumber ?? ""
            };
            try
            {
                var result = await headManagerServices.CreateHeadManager(headManager,request.password);
                CreatePersonResponse response = new CreatePersonResponse
                {
                    Id = result.Id,
                    FullNameAr = result.NameAr,
                    FullNameEN = result.NameEn,
                    PhoneNumber = result.PhoneNumber,
                    AddressAr = result.AddressAR,
                    AddressEn = result.AddressEN,
                };
                return ResponseHandler.Success(response, Meta:UserRoles.HeadManager);
            }
            catch (ErrorListExceptions ex)
            {
                return ResponseHandler.BadRequest<CreatePersonResponse>(errors:ex.Errors);
            }
            catch (Exception ex)
            {
                return ResponseHandler.BadRequest<CreatePersonResponse>(ex.Message);
            }
        }


        public async Task<Response<DeleteHeadManagerCommand>> Handle(DeleteHeadManagerCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await headManagerServices.DeleteHeadManager(request.HeadManagerId);
                return ResponseHandler.Success(request);
            }
            catch (ErrorListExceptions ex)
            {
                return ResponseHandler.BadRequest<DeleteHeadManagerCommand>(errors: ex.Errors);
            }
            catch (Exception ex)
            {
                return ResponseHandler.BadRequest<DeleteHeadManagerCommand>(ex.Message);
            }
        }

    }
}
