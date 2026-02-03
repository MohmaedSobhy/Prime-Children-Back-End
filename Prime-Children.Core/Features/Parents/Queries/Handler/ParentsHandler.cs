using MediatR;
using Prime_Children.Core.Common.DTO;
using Prime_Children.Core.Features.Parents.Commands.Models;
using Prime_Children.Core.Features.Parents.Queries.Models;
using Prime_Children.Core.Features.Parents.Queries.Response;
using Prime_Children.Core.Features.Teachers.Response;
using Prime_Children.Core.Response;
using Prime_Children.Services.Abstract;
using Prime_Children.Services.Services;
using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Parents.Queries.Handler
{
    public class ParentsHandler : 
        IRequestHandler<GetParentByIdQuery,Response<ParentDto>>,
        IRequestHandler<GetAllParentsByBranchId,Response<List<ParentDto>>>
    {
        private readonly IParentServices _parentService;

        public ParentsHandler(IParentServices parentService)
        {
            _parentService = parentService;
        }

        public async Task<Response<ParentDto>> Handle(GetParentByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _parentService.GetParentById(request.Id);
                ParentDto parent = ParentDto.MapFromEntity(result,request.lang);

                return ResponseHandler.Success(parent, Meta: UserRoles.Parent);
            }
            catch (Exception error)
            {
                return ResponseHandler.BadRequest<ParentDto>(error.Message);
            }
        }

        public async Task<Response<List<ParentDto>>> Handle(GetAllParentsByBranchId request, CancellationToken cancellationToken)
        {
            try
            {
                var parents = await _parentService
              .GetAllParentByBranchNurseryId(request.BranchId);

                var parentDtos = parents
                    .OfType<Parent>()
                    .Select(p => ParentDto.MapFromEntity(p, request.lang))
                    .ToList();

                return ResponseHandler.Success(
                    parentDtos,
                    Meta: UserRoles.Parent
                );
            }
            catch (Exception error)
            {
                return ResponseHandler.BadRequest<List<ParentDto>>(error.Message);
            }
        }
    }
}
