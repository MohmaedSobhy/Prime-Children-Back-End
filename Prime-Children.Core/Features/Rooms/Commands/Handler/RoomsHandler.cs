using MediatR;
using Prime_Children.Core.Features.Rooms.Commands.Model;
using Prime_Children.Core.Features.Rooms.Response;
using Prime_Children.Core.Features.Students.Queries.Response;
using Prime_Children.Core.Response;
using Prime_Children.Data.Entity;
using Prime_Children.Services.Abstract;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Rooms.Commands.Handler
{
    public class RoomsHandler :
        IRequestHandler<CreateRoomCommand, Response<RoomResponse>>,
        IRequestHandler<DeleteRoomCommand, Response<RoomResponse>>,
        IRequestHandler<AddStudentToRoomCommand, Response<StudentResponse>>
    {
        private readonly IRoomServices _roomService;
        private readonly IStudentServices _studentService;

        public RoomsHandler(IRoomServices roomService, IStudentServices studentService)
        {
            _roomService = roomService;
            _studentService = studentService;
        }
        public async Task<Response<RoomResponse>> Handle(CreateRoomCommand request, CancellationToken cancellationToken)
        {
            try
            {
                Room room = new Room
                {
                    NameEn = request.NameEn,
                    NameAr = request.NameAr,
                    BranchNurseryId = request.BranchId,
                };
                var result = await _roomService.CreateRoom(room);
                RoomResponse roomResponse = new RoomResponse
                {
                    Id = result.Id,
                    NameEn = result.NameEn,
                    NameAr = result.NameAr,
                    BranchId = result.BranchNurseryId,
                    students = new List<StudentResponse>()
                };
                return ResponseHandler.Created(roomResponse);
            }
            catch (Exception ex)
            {
                return ResponseHandler.BadRequest<RoomResponse>(ex.Message);
            }
        }

        public async Task<Response<RoomResponse>> Handle(DeleteRoomCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _roomService.DeleteRoom(request.Id);
                RoomResponse roomResponse = new RoomResponse
                {
                    Id = result.Id,
                    NameEn = result.NameEn,
                    NameAr = result.NameAr,
                    BranchId = result.BranchNurseryId,
                    students = new List<StudentResponse>()
                };
                return ResponseHandler.Created(roomResponse);

            }
            catch (Exception ex)
            {
                return ResponseHandler.BadRequest<RoomResponse>(ex.Message);
            }
        }

        public async Task<Response<StudentResponse>> Handle(AddStudentToRoomCommand request, CancellationToken cancellationToken)
        {
            try
            {

                var result = await _studentService.AddStudentToRoom(request.RoomId, request.StudentId);
                StudentResponse studentresponse = StudentResponse.Create(result, "ar");
                return ResponseHandler.Created(studentresponse);
            }
            catch (Exception ex)
            {
                return ResponseHandler.BadRequest<StudentResponse>(ex.Message);
            }
        }
    }
}
