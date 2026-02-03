using MediatR;
using Prime_Children.Core.Features.Students.Commands.Models;
using Prime_Children.Core.Response;
using Prime_Children.Services.Abstract;
using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Students.Commands.Handler
{
    public class StudentsHandler :
        IRequestHandler<CreateStudentCommand, Response<CreateStudentCommand>>,
        IRequestHandler<DeleteStudentCommand, Response<DeleteStudentCommand>>
    {
        private readonly IStudentServices studentServices;

        public StudentsHandler(IStudentServices studentServices)
        {
            this.studentServices = studentServices;
        }

        public async Task<Response<CreateStudentCommand>> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
        {
            try
            {
                Student student = new Student();
                student.NameAR=request.NameAR;
                student.NameEn=request.NameEn;
                student.Age =request.Age;
                student.ParentId=request.ParentId;
                student.BranchNurseryId =request.BranchId;

                var result = await  studentServices.CreateStudent(student);
                return ResponseHandler.Created(request, "Student created successfully");
            }
            catch (Exception error)
            {
                return ResponseHandler.BadRequest<CreateStudentCommand>(error.Message);
            }
        }

        public async Task<Response<DeleteStudentCommand>> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await studentServices.DeleteStudent(request.Id);
                return ResponseHandler.Created(request, "Student created successfully");
            }
            catch (Exception error)
            {
                return ResponseHandler.BadRequest<DeleteStudentCommand>(error.Message);
            }
        }
    }
}
