using MediatR;
using Prime_Children.Core.Features.Students.Queries.Response;
using Prime_Children.Core.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Rooms.Commands.Model
{
    public class AddStudentToRoomCommand : IRequest<Response<StudentResponse>>
    {
        public int RoomId { get; set; }
        public int StudentId { get; set; }
    }
}
