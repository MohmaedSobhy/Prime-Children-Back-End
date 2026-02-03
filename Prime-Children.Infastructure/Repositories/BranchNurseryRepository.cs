using Microsoft.EntityFrameworkCore;
using Prime_Children.Data.Entity;
using Prime_Children.Infastructure.Abstract;
using Prime_Children_Infastructure.Data_Base;


namespace Prime_Children.Infastructure.Repositories
{
    public class BranchNurseryRepository : GenericRepositoryAsync<BranchNursery> , IBranchNurseryRepository
    {
        public BranchNurseryRepository(PrimeChildrenDB context) : base(context)
        {

        }

        public async Task<BranchNursery?> GetBranchStudents(int id)
        {
            BranchNursery? branch = await _context.Set<BranchNursery>().Include(b => b.Students).FirstOrDefaultAsync(b => b.Id == id);
            return branch;
        }

        public override async Task<BranchNursery?> GetByIdAsync(int id)
        {
           BranchNursery? branch = await _context.Set<BranchNursery>().Include(b => b.Rooms).FirstOrDefaultAsync(b => b.Id == id);
            if (branch == null) return null;

            branch.Nursery = await _context.Set<MainNursery>().FirstAsync(n => n.Id == branch.MainNurseryId);

            branch.BranchManager = await _context.Set<Manager>().FirstAsync(m => m.Id == branch.ManagerId);

            return branch;

        }

        

    }
}
