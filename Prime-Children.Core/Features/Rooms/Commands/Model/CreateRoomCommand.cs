using MediatR;
using Prime_Children.Core.Features.Parents.Queries.Response;
using Prime_Children.Core.Features.Rooms.Response;
using Prime_Children.Core.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Rooms.Commands.Model
{
    public class CreateRoomCommand : IRequest<Response<RoomResponse>>
    {
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public int BranchId { get; set; }
    }
}
