using Prime_Children.Data.Entity;
using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Services.Abstract
{
    public interface IBranchNurseryServices
    {
       
        public Task<BranchNursery> CreateBranchNursery(BranchNursery branch);

        public Task<BranchNursery> GetBranchNurseryById(int branchId);

        public Task<BranchNursery> DeleteBranch(int branchId);

        public Task<BranchNursery> UpdateBranchManager(int branchId, string managerId);

        public Task<List<Student>> getBranchStudents(int branchId);

    }
}
