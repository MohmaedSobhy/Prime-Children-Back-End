using MediatR;
using Prime_Children.Core.Features.Attendances.Command.Model;
using Prime_Children.Core.Features.Branch_Nursery.Commands.Models;
using Prime_Children.Core.Features.NurseryBranch.Response;
using Prime_Children.Core.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Attendances.Command.Handler
{
    public class AttandancesHandler :
         IRequestHandler<CreateAttendancesForStudentCommand, Response<CreateAttendancesForStudentCommand>>,
         IRequestHandler<CreateAttendancesForTeacherCommand, Response<CreateAttendancesForTeacherCommand>>
    {
        public Task<Response<CreateAttendancesForStudentCommand>> Handle(CreateAttendancesForStudentCommand request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task<Response<CreateAttendancesForTeacherCommand>> Handle(CreateAttendancesForTeacherCommand request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
