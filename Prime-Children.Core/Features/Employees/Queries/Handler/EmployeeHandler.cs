using MediatR;
using Prime_Children.Core.Common.DTO;
using Prime_Children.Core.Features.Employees.Queries.Models;
using Prime_Children.Core.Features.Head_Manager.Queries.Models;
using Prime_Children.Core.Response;
using Prime_Children.Services.Abstract;
using Prime_Children.Services.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Employees.Queries.Handler
{
    public class EmployeeHandler : IRequestHandler<GetEmployeeByIdQuery, Response<PersonDTO>>,
          IRequestHandler<GetListOfEmployeeQuery, Response<List<PersonDTO>>>
    {
        private readonly IEmployeeServices employeeServices;

        public EmployeeHandler(IEmployeeServices employeeServices)
        {
            this.employeeServices = employeeServices;
        }
        public async Task<Response<List<PersonDTO>>> Handle(GetListOfEmployeeQuery request, CancellationToken cancellationToken)
        {
            try
            {

                var employees = await employeeServices.GetAllEmployee();


                var employeesList = employees
                    .Select(entity => PersonDTO.MapFromEntity(entity, request.language))
                    .ToList();
                return ResponseHandler.Success(employeesList);
            }
            catch (Exception ex)
            {
              
                return ResponseHandler.BadRequest<List<PersonDTO>>(ex.Message);
            }


        }

        public async Task<Response<PersonDTO>> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await employeeServices.GetEmployeeById(request.Id);
                PersonDTO employee = PersonDTO.MapFromEntity(result, request.Language);
                return ResponseHandler.Success(employee);
            }
            catch (Exception ex)
            {
                return ResponseHandler.BadRequest<PersonDTO>();
            }
        }
    }
}
