using Prime_Children.Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Infastructure.Abstract
{
    public interface IRoomRepository : IGenericRepositoryAsync<Room>
    {
        public Task<Room?> GetRoomByNameAndBranchAsync(string nameEn, int branchId);

        public Task<IQueryable<Room>> GetRoomsByBranchId(int branchId);

        public Task<Room?> GetRoomDetailsById(int roomId);


    }
}
