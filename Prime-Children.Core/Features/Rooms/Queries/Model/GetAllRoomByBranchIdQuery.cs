using MediatR;
using Prime_Children.Core.Features.Rooms.Response;
using Prime_Children.Core.Response;
using Prime_Children.Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Rooms.Queries.Model
{
    public class GetAllRoomByBranchIdQuery : IRequest<Response<List<RoomResponse>>>
    {
        public int Id { get; set; }
        public string lang  { get; set; }

        public GetAllRoomByBranchIdQuery(int id, string lang)
        {
            this.Id = id;
            this.lang = lang;
        }


    }
}
