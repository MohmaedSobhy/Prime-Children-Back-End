using MediatR;
using Prime_Children.Core.Common.DTO;
using Prime_Children.Core.Errors_Exception;
using Prime_Children.Core.Features.Managers.Commands.Models;
using Prime_Children.Core.Features.Teachers.Commands.Models;
using Prime_Children.Core.Response;
using Prime_Children.Data.Entity;
using Prime_Children.Services.Abstract;
using Prime_Children.Services.Services;
using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Managers.Commands.Handler
{
    public class ManagerHandler : IRequestHandler<CreateManagerCommand, Response<CreatePersonResponse>>,
         IRequestHandler<DeleteManagerCommand, Response<DeleteManagerCommand>>
    {
        private readonly IManagerServices managerServices;

        public ManagerHandler(IManagerServices managerServices)
        {
            this.managerServices = managerServices;
        }
        public async Task<Response<CreatePersonResponse>> Handle(CreateManagerCommand request, CancellationToken cancellationToken)
        {
            var manager = new Manager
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
                var result = await managerServices.CreateManager(manager, request.password);
                CreatePersonResponse response= new CreatePersonResponse
                {
                    Id = result.Id,
                    FullNameAr = result.NameAr,
                    FullNameEN = result.NameEn,
                    AddressAr = result.AddressAR,
                    AddressEn = result.AddressEN,
                    PhoneNumber = result.PhoneNumber,
                };
                return ResponseHandler.Success(response, Meta: UserRoles.Manager);
            }
            catch (ErrorListExceptions ex)
            {
                return ResponseHandler.BadRequest<CreatePersonResponse>(errors: ex.Errors);
            }
            catch (Exception ex)
            {
                return ResponseHandler.BadRequest<CreatePersonResponse>(ex.Message);
            }
        }
        public async Task<Response<DeleteManagerCommand>> Handle(DeleteManagerCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await managerServices.DeleteManagerId(request.Id);
                return ResponseHandler.Success(request);
            }
            catch (ErrorListExceptions ex)
            {
                return ResponseHandler.BadRequest<DeleteManagerCommand>(errors: ex.Errors);
            }
            catch (Exception ex)
            {
                return ResponseHandler.BadRequest<DeleteManagerCommand>(ex.Message);
            }
        }

       
    }
}
