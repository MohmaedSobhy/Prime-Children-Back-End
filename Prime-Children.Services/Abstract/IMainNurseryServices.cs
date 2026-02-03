using Prime_Children.Data.Entity;
using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Services.Abstract
{
    public interface IMainNurseryServices
    {
        public Task<MainNursery> CreateNursery(MainNursery nursery);
        public Task<MainNursery>  GetNurseryById(int Id);
        public Task<MainNursery> DeleteNursery(int Id);

        public Task<MainNursery> GetNurseryByHeadManagerId(string Id);

    }
}
