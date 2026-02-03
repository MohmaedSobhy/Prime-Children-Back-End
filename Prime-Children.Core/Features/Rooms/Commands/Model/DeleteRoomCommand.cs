using MediatR;
using Prime_Children.Core.Features.Rooms.Response;
using Prime_Children.Core.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Rooms.Commands.Model
{
    public class DeleteRoomCommand : IRequest<Response<RoomResponse>>
    {
        public int Id { get; set; }

    }
}
