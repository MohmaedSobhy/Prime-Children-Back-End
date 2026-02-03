using Prime_Children.Data.Entity;
using Prime_Children.Infastructure.Abstract;
using Prime_Children.Services.Abstract;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Services.Services
{
    public class RoomServices : IRoomServices
    {
        private readonly IRoomRepository roomRepository;
        private readonly IBranchNurseryRepository branchNurseryRepository;

        public RoomServices(IRoomRepository roomRepository, IBranchNurseryRepository branchNurseryRepository)
        {
            this.roomRepository = roomRepository;
            this.branchNurseryRepository = branchNurseryRepository;
        }

        public async Task<Room> CreateRoom(Room room)
        {
            
            var branch = await branchNurseryRepository.GetByIdAsync(room.BranchNurseryId);
            if (branch == null)
                throw new InvalidOperationException($"Branch does not exist.");

            var existingRoom = await roomRepository.GetRoomByNameAndBranchAsync(room.NameEn, room.BranchNurseryId);
            if (existingRoom != null)
                throw new InvalidOperationException($"A room name already exists in this branch.");

            room.Branch = branch;

            var createdRoom = await roomRepository.AddAsync(room);
          
            if (createdRoom == null || createdRoom.Id == 0)
                throw new InvalidOperationException("Failed to create the room.");

            return createdRoom;
        }

        public async Task<Room> DeleteRoom(int id)
        {
            var room = await roomRepository.GetByIdAsync(id);
            if (room == null)
                throw new InvalidOperationException($"Room with Id {id} does not exist.");

             await roomRepository.DeleteAsync(room);
            return room;
        }

        public async Task<Room> GetRoomById(int id)
        {
            var room = await roomRepository.GetByIdAsync(id);
            if (room == null)
                throw new InvalidOperationException($"Room with Id  does not exist.");

            return room;
        }

        public async Task<Room> GetRoomDetails(int id)
        {
            var room = await roomRepository.GetRoomDetailsById(id);
            if(room == null)
                throw new InvalidOperationException($"Room with Id does not exist.");
            return room;
        }

        public async Task<IQueryable<Room>> GetRoomsByBranchId(int branchId)
        {
            var branch = await branchNurseryRepository.GetByIdAsync(branchId);
            if (branch == null)
                throw new InvalidOperationException($"Branch does not exist.");

            return await roomRepository.GetRoomsByBranchId(branchId);
        }

        public async Task<Room> UpdateRoom(Room room)
        {
            
            var existingRoom = await roomRepository.GetByIdAsync(room.Id);
            if (existingRoom == null)
                throw new InvalidOperationException($"Room with Id {room.Id} does not exist.");

            var branch = await branchNurseryRepository.GetByIdAsync(room.BranchNurseryId);
            if (branch == null)
                throw new InvalidOperationException($"Branch with Id {room.BranchNurseryId} does not exist.");

            // Update properties
            existingRoom.NameEn = room.NameEn;
            existingRoom.NameAr = room.NameAr;
            existingRoom.BranchNurseryId = room.BranchNurseryId;
            existingRoom.Branch = branch;

            await roomRepository.UpdateAsync(existingRoom);
            return room;
        }
    }
}
