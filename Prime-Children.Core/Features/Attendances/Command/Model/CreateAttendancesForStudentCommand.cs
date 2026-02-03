using MediatR;
using Prime_Children.Core.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Attendances.Command.Model
{
    public class CreateAttendancesForStudentCommand : IRequest<Response<CreateAttendancesForStudentCommand>>
    {
        public int studentId { get; set; }
        public CreateAttendancesForStudentCommand(int studentId) { 
         this.studentId = studentId;
        }
    }
}
