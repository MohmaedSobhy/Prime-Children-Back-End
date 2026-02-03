using Prime_Children.Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Services.Abstract
{
    public interface IRoomServices
    {
        public Task<Room> CreateRoom(Room room);
        public Task<Room> DeleteRoom(int id);
        public Task<Room> GetRoomById(int id);
        public Task<Room> UpdateRoom(Room room);

        public Task<Room> GetRoomDetails(int id);

        public Task<IQueryable<Room>> GetRoomsByBranchId(int branchId);

    }
}
