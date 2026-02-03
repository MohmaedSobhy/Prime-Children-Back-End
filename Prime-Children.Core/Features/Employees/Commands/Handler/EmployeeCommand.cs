using MediatR;
using Prime_Children.Core.Common.DTO;
using Prime_Children.Core.Errors_Exception;
using Prime_Children.Core.Features.UserDataEntry.Commands.Models;
using Prime_Children.Core.Response;
using Prime_Children.Data.Entity;
using Prime_Children.Services.Abstract;
using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.UserDataEntry.Commands.Handler
{
    public class EmployeeCommand : 
        IRequestHandler<CreateEmployeeCommand, Response<CreatePersonResponse>>,
        IRequestHandler<DeleteEmployeeCommand, Response<DeleteEmployeeCommand>>
    {

        private readonly IEmployeeServices userDataEntryServices;

        public EmployeeCommand(IEmployeeServices userDataEntryServices)
        {
            this.userDataEntryServices = userDataEntryServices;
        }

        public async Task<Response<CreatePersonResponse>> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
        {
         
            var headManager = new Employee
            {
                UserName = request.PhoneNumber,
                PhoneNumber = request.PhoneNumber,
                NameAr = request.FullNameAr,
                NameEn = request.FullNameEN,
                AddressAR = request.AddressAr,
                AddressEN = request.AddressEn,
                AdditionalPhoneNumber=request.SecondPhoneNumber??""
            };
            try
            {
                var result = await userDataEntryServices.CreateEmployee(headManager, request.password);
                CreatePersonResponse response = new CreatePersonResponse
                {
                    Id = result.Id,
                    FullNameAr = result.NameAr,
                    FullNameEN = result.NameEn,
                    AddressAr = result.AddressAR,
                    AddressEn = result.AddressEN,
                    PhoneNumber = result.PhoneNumber,
                };
                return ResponseHandler.Success(response, Meta: UserRoles.Employee);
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

        public async Task<Response<DeleteEmployeeCommand>> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await userDataEntryServices.DeleteEmployee(request.UserDataEntryId);
                return ResponseHandler.Success(request);
            }
            catch (ErrorListExceptions ex)
            {
                return ResponseHandler.BadRequest<DeleteEmployeeCommand>(errors: ex.Errors);
            }
            catch (Exception ex)
            {
                return ResponseHandler.BadRequest<DeleteEmployeeCommand>(ex.Message);
            }
        }
    }
}
