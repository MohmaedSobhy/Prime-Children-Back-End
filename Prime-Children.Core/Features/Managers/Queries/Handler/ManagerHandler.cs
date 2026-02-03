using MediatR;
using Prime_Children.Core.Features.Managers.Commands.Models;
using Prime_Children.Core.Features.Managers.Queries.Models;
using Prime_Children.Core.Features.Managers.Queries.Response;
using Prime_Children.Core.Features.Teachers.Response;
using Prime_Children.Core.Response;
using Prime_Children.Services.Abstract;
using Prime_Children.Services.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Managers.Queries.Handler
{
    public class ManagerHandler : IRequestHandler<GetManagerByIdQuery, Response<ManagerDTO>>
    {
        private readonly IManagerServices managerServices;
        
        public ManagerHandler(IManagerServices managerServices)
        {
            this.managerServices = managerServices;
        }

        public async Task<Response<ManagerDTO>> Handle(GetManagerByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await managerServices.GetManagerById(request.Id);
                ManagerDTO managerDto = ManagerDTO.MapFromEntity(result, request.Language);
                return ResponseHandler.Success(managerDto);
            }
            catch (Exception ex)
            {
                return ResponseHandler.BadRequest<ManagerDTO>(ex.Message);
            }
        }

        
    }
}
