using Prime_Children.Data.Entity;
using Prime_Children.Infastructure.Repositories;

namespace Prime_Children.Infastructure.Abstract
{
    public interface IBranchNurseryRepository : IGenericRepositoryAsync<BranchNursery>
    {
        public Task<BranchNursery?> GetBranchStudents(int id);
    }
}
