using MediatR;
using Prime_Children.Core.Common.DTO;
using Prime_Children.Core.Features.Head_Manager.Queries.Models;
using Prime_Children.Core.Response;
using Prime_Children.Data.Entity;
using Prime_Children.Services.Abstract;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Head_Manager.Queries.Handler
{
    public class HeadManagerHandler : 
        IRequestHandler<GetHeadManagerByIdQuery, Response<PersonDTO>>,
          IRequestHandler<GetListOfHeadManagerQuery, Response<List<PersonDTO>>>
    {
        private readonly IHeadManagerServices _headManagerService;

        public HeadManagerHandler(IHeadManagerServices headManagerService)
        {
            _headManagerService = headManagerService;
        }

        public async Task<Response<PersonDTO>> Handle(GetHeadManagerByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _headManagerService.GetHeadManager(request.Id);
                PersonDTO headManagerDTO = PersonDTO.MapFromEntity(result, request.Language);
                return ResponseHandler.Success(headManagerDTO);
            }
            catch (Exception ex)
            {
                return ResponseHandler.BadRequest<PersonDTO>();
            }
        }

        public async Task<Response<List<PersonDTO>>> Handle(GetListOfHeadManagerQuery request, CancellationToken cancellationToken)
        {
            try
            {
                
                var headManagers = await _headManagerService.GetAllHeadManager();

                var headManagerDTOs = headManagers
                    .Select(entity => PersonDTO.MapFromEntity(entity, request.language))
                    .ToList();

                // 3. Return a success response
                return ResponseHandler.Success(headManagerDTOs);
            }
            catch (Exception ex)
            {
                // Log ex here if you have a logger
                return ResponseHandler.BadRequest<List<PersonDTO>>(ex.Message);
            }
        }
    }
}
