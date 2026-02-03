using MediatR;
using Prime_Children.Core.Common.DTO;
using Prime_Children.Core.Features.Teachers.Commands.Models;
using Prime_Children.Core.Features.Teachers.Queries.Models;
using Prime_Children.Core.Features.Teachers.Response;
using Prime_Children.Core.Response;
using Prime_Children.Services.Abstract;
using Prime_Children.Services.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Teachers.Queries.Handler
{
    public class TeacherHandler : IRequestHandler<GetTeacherByIdQuery, Response<TeacherDTO>>,
         IRequestHandler<GetAllTeacherByBranchNurseryId, Response<List<TeacherDTO>>>
    {
        private readonly ITeacherServices _teacherService;

        public TeacherHandler(ITeacherServices teacherService)
        {
            _teacherService = teacherService;
        }

        public async Task<Response<TeacherDTO>> Handle(GetTeacherByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _teacherService.GetTeacherById(request.TeacherId);
                TeacherDTO teacherDto = TeacherDTO.MapFromEntity(result, request.Language);
                return ResponseHandler.Success(teacherDto);
            }
            catch (Exception ex)
            {
                return ResponseHandler.BadRequest<TeacherDTO>(ex.Message);
            }
        }

        public async Task<Response<List<TeacherDTO>>> Handle(GetAllTeacherByBranchNurseryId request, CancellationToken cancellationToken)
        {
            try
            {

                var teachers = await _teacherService.GetAllTeacherByBranchNurseryId(request.BranchNurseryId);


                var headManagerDTOs = teachers
                    .Select(entity => TeacherDTO.MapFromEntity(entity, request.Language))
                    .ToList();
                return ResponseHandler.Success(headManagerDTOs);
            }
            catch (Exception ex)
            {
                return ResponseHandler.BadRequest<List<TeacherDTO>>(ex.Message);
            }

        }
    }
}
