using MediatR;
using Prime_Children.Core.Features.Rooms.Commands.Model;
using Prime_Children.Core.Features.Rooms.Queries.Model;
using Prime_Children.Core.Features.Rooms.Response;
using Prime_Children.Core.Features.Students.Queries.Response;
using Prime_Children.Core.Response;
using Prime_Children.Services.Abstract;


namespace Prime_Children.Core.Features.Rooms.Queries.Handler
{
    public class RoomHandler : 
        IRequestHandler<GetAllStudentsInRoomQuery, Response<RoomResponse>>,
        IRequestHandler<GetAllRoomByBranchIdQuery, Response<List<RoomResponse>>>
    {
        private readonly IRoomServices _roomServices;
        private readonly IBranchNurseryServices _branchNurseryServices;

        public RoomHandler(IRoomServices roomServices, IBranchNurseryServices branchNurseryServices)
        {
            _roomServices = roomServices;
            _branchNurseryServices = branchNurseryServices;
        }

        public async Task<Response<RoomResponse>> Handle(GetAllStudentsInRoomQuery request, CancellationToken cancellationToken)
        {
            try
            {
             
                var room = await _roomServices.GetRoomDetails(request.RoomId);

                var roomResponse = new RoomResponse
                {
                    Id = room.Id,
                    NameEn = room.NameEn,
                    NameAr = room.NameAr,
                    BranchId = room.BranchNurseryId,
                    students = room.Students.Select(s => StudentResponse.Create(s, request.lang)).ToList(),
                };

                return ResponseHandler.Success(roomResponse); 
            }
            catch (Exception ex)
            {
                return ResponseHandler.BadRequest<RoomResponse>(ex.Message);
            }
        }

        public async Task<Response<List<RoomResponse>>> Handle(GetAllRoomByBranchIdQuery request, CancellationToken cancellationToken)
        {
            try
            {

                var branch = await _branchNurseryServices.GetBranchNurseryById(request.Id);

               var listOffRooms=  branch.Rooms.Select(s =>  RoomResponse.Create(s,request.lang)).ToList();
                
                return ResponseHandler.Success(listOffRooms);
            }
            catch (Exception ex)
            {
                return ResponseHandler.BadRequest<List<RoomResponse>>(ex.Message);
            }
        }
    }
}
