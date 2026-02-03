using Prime_Children.Core.Features.Students.Queries.Response;
using Prime_Children.Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Rooms.Response
{
    public class RoomResponse
    {
        public int Id { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public int BranchId { get; set; }
        public List<StudentResponse> students { get; set; }


        public static RoomResponse Create(Room room,string lang)
        {
            return new RoomResponse
            {
                Id = room.Id,
                NameEn = room.NameEn,
                NameAr = room.NameAr,
                BranchId = room.BranchNurseryId,
                students = new List<StudentResponse>(),
            };
        }
    }
}
