using MediatR;
using Prime_Children.Core.Features.Rooms.Queries.Model;
using Prime_Children.Core.Features.Students.Queries.Models;
using Prime_Children.Core.Features.Students.Queries.Response;
using Prime_Children.Core.Response;
using Prime_Children.Data.Entity;
using Prime_Children.Infastructure.Abstract;
using Prime_Children.Services.Abstract;
using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Students.Queries.Handler
{
    public class StudentHandler : 
        IRequestHandler<GetAllStudentsNotAssignToRoomQuery, Response<List<StudentResponse>>>,
        IRequestHandler<GetAllStudentsByBranchIdQuery, Response<List<StudentResponse>>>,
        IRequestHandler<GetAllStudentsByMainNurseryQuery, Response<List<StudentResponse>>>,
        IRequestHandler<GetAllStudentsByParentIdQuery, Response<List<StudentResponse>>>,
        IRequestHandler<GetStudentDetailsQuery, Response<StudentDetailsResponse>>
    {
        private readonly IStudentServices studentServices;
        private readonly IBranchNurseryServices branchNurseryServices;
        private readonly IMainNurseryServices mainNurseryServices;

        public StudentHandler(
              IStudentServices studentServices,
              IBranchNurseryServices branchNurseryServices,
              IMainNurseryServices mainNurseryServices)
        {
            this.studentServices = studentServices;
            this.branchNurseryServices = branchNurseryServices;
            this.mainNurseryServices = mainNurseryServices;
        }

        public async Task<Response<List<StudentResponse>>> Handle(GetAllStudentsNotAssignToRoomQuery request, CancellationToken cancellationToken)
        {

            try
            {
                var students = await studentServices.GetStudentsNotAssignedToRoomInMyBranch(request.branchId);
                var response = students.Select(student => StudentResponse.Create(student, request.lang)).ToList();
                return ResponseHandler.Success(response);
            }
            catch (Exception ex)
            {
                return ResponseHandler.BadRequest<List<StudentResponse>>(ex.Message);
            }
        }

        public async Task<Response<List<StudentResponse>>> Handle(GetAllStudentsByBranchIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var students = await studentServices.GetStudentsByBranchId(request.BranchId);
                var response = students.Select(student => StudentResponse.Create(student, request.lang)).ToList();
                return ResponseHandler.Success(response);
            }
            catch (Exception ex)
            {
                return ResponseHandler.BadRequest<List<StudentResponse>>(ex.Message);
            }
        }

        public async Task<Response<List<StudentResponse>>> Handle(GetAllStudentsByMainNurseryQuery request, CancellationToken cancellationToken)
        {
            try
            {
              
                MainNursery mainNursery = await mainNurseryServices.GetNurseryById(request.MainNurseryId);
                List<StudentResponse> allStudents=new List<StudentResponse>();
                foreach(BranchNursery branch in mainNursery.Branches)
                {
                    var studentsBranch = await studentServices.GetStudentsByBranchId(branch.Id);
                   var studentsResponse=  studentsBranch.Select(student => StudentResponse.Create(student, request.lang)).ToList();
                  allStudents.AddRange(studentsResponse);
                }
                return ResponseHandler.Success(allStudents);
            }
            catch (Exception ex)
            {
                return ResponseHandler.BadRequest<List<StudentResponse>>(ex.Message);
            }
        }

        public async Task<Response<List<StudentResponse>>> Handle(GetAllStudentsByParentIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var students= await studentServices.GetStudentsByParentId(request.ParentId);
                var response=  students.Select(student => StudentResponse.Create(student, request.lang)).ToList();
                return ResponseHandler.Success(response);

            }
            catch(Exception ex)
            {
                return ResponseHandler.BadRequest<List<StudentResponse>>(ex.Message);
            }
        }

        public async Task<Response<List<StudentResponse>>> Handle(GetAllStudentsInRoomQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var students = await studentServices.GetStudentsByRoomId(request.RoomId);
                var response = students.Select(student => StudentResponse.Create(student, request.lang)).ToList();
                return ResponseHandler.Success(response);

            }
            catch (Exception ex)
            {
                return ResponseHandler.BadRequest<List<StudentResponse>>(ex.Message);
            }
        }

        public Task<Response<StudentDetailsResponse>> Handle(GetStudentDetailsQuery request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
