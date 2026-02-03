using Microsoft.EntityFrameworkCore;
using Prime_Children.Data.Entity;
using Prime_Children.Infastructure.Abstract;
using Prime_Children_Data.Entity;
using Prime_Children_Infastructure.Data_Base;
using System;
using System.Collections.Generic;
using System.Text;
using static Azure.Core.HttpHeader;

namespace Prime_Children.Infastructure.Repositories
{
    public class RoomRepository : GenericRepositoryAsync<Room>, IRoomRepository
    {
        public RoomRepository(PrimeChildrenDB context) : base(context)
        {

        }

        public async Task<Room?> GetRoomByNameAndBranchAsync(string nameEn, int branchId)
        {
            return await _context.Rooms
                 .Where(r => r.NameEn == nameEn && r.BranchNurseryId == branchId)
                 .FirstOrDefaultAsync();
        }

        public async Task<Room?> GetRoomDetailsById(int roomId)
        {
            return await _context.Rooms
                 .Where(r => r.Id==roomId)
                 .Include(r => r.Students)
                 .FirstOrDefaultAsync();
        }

        public async Task<IQueryable<Room>> GetRoomsByBranchId(int branchId)
        {
            IQueryable<Room> query = _context.Rooms
                                     .Where(r => r.BranchNurseryId == branchId);

            return query;
                                           
        }
    }
}
