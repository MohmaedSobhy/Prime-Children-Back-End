using MediatR;
using Prime_Children.Core.Common.DTO;
using Prime_Children.Core.Errors_Exception;
using Prime_Children.Core.Features.Parents.Commands.Models;
using Prime_Children.Core.Features.Teachers.Commands.Models;
using Prime_Children.Core.Response;
using Prime_Children.Data.Entity;
using Prime_Children.Services.Abstract;
using Prime_Children.Services.Services;
using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Parents.Commands.Handler
{
    public class ParentsHandler :
        IRequestHandler<CreateParentsCommand, Response<CreatePersonResponse>>,
        IRequestHandler<DeleteParentCommand,Response<DeleteParentCommand>>
    {
        private readonly IParentServices parentServices;

        public ParentsHandler(IParentServices parentServices)
        {
            this.parentServices = parentServices;
        }


        public async Task<Response<CreatePersonResponse>> Handle(CreateParentsCommand request, CancellationToken cancellationToken)
        {
            var parent = new Parent
            {
                UserName = request.PhoneNumber,
                PhoneNumber = request.PhoneNumber,
                NameAr = request.FullNameAr,
                NameEn = request.FullNameEN,
                AddressAR = request.AddressAr,
                AddressEN = request.AddressEn,
                BranchNurseryId = request.BranchId,
                AdditionalPhoneNumber = request.SecondPhoneNumber ?? ""
            };
            try
            {
                var result = await parentServices.CreateParent(parent, request.password);
                CreatePersonResponse response = new CreatePersonResponse
                {
                    Id = result.Id,
                    FullNameAr = result.NameAr,
                    FullNameEN = result.NameEn,
                    AddressAr = result.AddressAR,
                    AddressEn = result.AddressEN,
                    PhoneNumber = result.PhoneNumber,
                };
                return ResponseHandler.Success(response, Meta: UserRoles.Parent);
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

        public async Task<Response<DeleteParentCommand>> Handle(DeleteParentCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await parentServices.DeleteParentId(request.Id);
                return ResponseHandler.Success(request);
            }
            catch (ErrorListExceptions ex)
            {
                return ResponseHandler.BadRequest<DeleteParentCommand>(errors: ex.Errors);
            }
            catch (Exception ex)
            {
                return ResponseHandler.BadRequest<DeleteParentCommand>(ex.Message);
            }
        }
    }
}
