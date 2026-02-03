using Microsoft.EntityFrameworkCore;
using Prime_Children.Data.Entity;
using Prime_Children.Infastructure.Abstract;
using Prime_Children_Infastructure.Data_Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Infastructure.Repositories
{
    public class MainNurseryRepository: GenericRepositoryAsync<MainNursery>,IMainNurseryRepository
    {
        public MainNurseryRepository(PrimeChildrenDB context) : base(context)
        {

        }

        public async Task<MainNursery?> GetMainNurseryByHeadManagerIdAsync(string managerId)
        {
            var branch = await _context.Set<MainNursery>()
                .Include(b => b.HeadManager)
                .Include(b => b.Branches)
              .FirstOrDefaultAsync(b => b.HeadManagerId == managerId);

            return branch;
        }
        public override async Task<MainNursery?> GetByIdAsync(int id)
        {
            return await _context.Set<MainNursery>()
                .Include(b => b.HeadManager)
                .Include(b => b.Branches)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

    }
}
