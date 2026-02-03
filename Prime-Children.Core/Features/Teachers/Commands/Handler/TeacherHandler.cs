using MediatR;
using Prime_Children.Core.Common.DTO;
using Prime_Children.Core.Errors_Exception;
using Prime_Children.Core.Features.Head_Manager.Commands.Models;
using Prime_Children.Core.Features.Teachers.Commands.Models;
using Prime_Children.Core.Features.Teachers.Response;
using Prime_Children.Core.Response;
using Prime_Children.Data.Entity;
using Prime_Children.Services.Abstract;
using Prime_Children.Services.Services;
using Prime_Children_Data.Entity;

namespace Prime_Children.Core.Features.Teahers.Commands.Handler
{
    public class TeacherHandler : IRequestHandler<CreateTeacherCommand, Response<CreatePersonResponse>>,
         IRequestHandler<DeleteTeacherCommand, Response<DeleteTeacherCommand>>
    {
        private readonly ITeacherServices teacherServices;

        public TeacherHandler(ITeacherServices teacherServices)
        {
            this.teacherServices = teacherServices;
        }

        public async Task<Response<CreatePersonResponse>> Handle(CreateTeacherCommand request, CancellationToken cancellationToken)
        {
            var teacher = new Teacher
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
                var result = await teacherServices.CreateTeacher(teacher, request.password);
                CreatePersonResponse response = new CreatePersonResponse
                {
                    Id = result.Id,
                    FullNameAr = result.NameAr,
                    FullNameEN = result.NameEn,
                    AddressAr = result.AddressAR,
                    AddressEn = result.AddressEN,
                    PhoneNumber = result.PhoneNumber,
                    
                };
                return ResponseHandler.Success(response, Meta: UserRoles.Teacher);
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
        public async Task<Response<DeleteTeacherCommand>> Handle(DeleteTeacherCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await teacherServices.DeleteTeacherId(request.Id);
                return ResponseHandler.Success(request);
            }
            catch (ErrorListExceptions ex)
            {
                return ResponseHandler.BadRequest<DeleteTeacherCommand>(errors: ex.Errors);
            }
            catch (Exception ex)
            {
                return ResponseHandler.BadRequest<DeleteTeacherCommand>(ex.Message);
            }
        }
    }
}

