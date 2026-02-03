using MediatR;
using Prime_Children.Core.Features.Rooms.Response;
using Prime_Children.Core.Features.Students.Queries.Response;
using Prime_Children.Core.Response;
using Prime_Children.Infastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Rooms.Queries.Model
{
    public class GetAllStudentsInRoomQuery : IRequest<Response<RoomResponse>>
    {
        public int RoomId { get; set; }
        public string lang { get; set; }

        public GetAllStudentsInRoomQuery(int roomId, string lang)
        {
            RoomId = roomId;
            this.lang = lang;
        }

    }
}
