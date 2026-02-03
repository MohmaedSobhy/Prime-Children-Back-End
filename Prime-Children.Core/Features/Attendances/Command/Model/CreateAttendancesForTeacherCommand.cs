using MediatR;
using Prime_Children.Core.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Attendances.Command.Model
{
    public class CreateAttendancesForTeacherCommand : IRequest<Response<CreateAttendancesForTeacherCommand>>
    {
        public string teacherId { get; set;  }

        public CreateAttendancesForTeacherCommand(string teacherId)
        {
            this.teacherId = teacherId;
        }
    }
}
