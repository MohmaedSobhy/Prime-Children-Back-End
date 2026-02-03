using Microsoft.AspNetCore.Identity;
using Prime_Children.Data.Entity;
using Prime_Children.Infastructure.Abstract;
using Prime_Children.Services.Abstract;
using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Services.Services
{
    public class BranchNurseryServices : IBranchNurseryServices
    {
        private readonly IBranchNurseryRepository branchRepository;
        private readonly IMainNurseryRepository mainBranchRepository;
        private readonly UserManager<Person> _userManager;

        public BranchNurseryServices(IBranchNurseryRepository branchRepository,
            IMainNurseryRepository mainBranchRepository,
            UserManager<Person> userManager)
        {
            this.branchRepository = branchRepository;
            this.mainBranchRepository = mainBranchRepository;
            _userManager = userManager;
        }

        public async Task<BranchNursery> CreateBranchNursery(BranchNursery branch)
        {
            
                var mainBranch = await mainBranchRepository.GetByIdAsync(branch.MainNurseryId);
                if(mainBranch == null)
                {
                    throw new Exception("Main Nursery Not Found");
                }
                var user = await _userManager.FindByIdAsync(branch.ManagerId);

                if(user == null)
                {
                    throw new Exception("Manager Not Found");
                }

                await branchRepository.AddAsync(branch);

                return branch;          
        }

        public async Task<BranchNursery> DeleteBranch(int branchId)
        {
            var branch = await branchRepository.GetByIdAsync(branchId);
            if(branch == null)
            {
                throw new Exception("Branch Nursery Not Found");
            }
            
            await branchRepository.DeleteAsync(branch);

            return branch;

        }

        public async Task<BranchNursery> GetBranchNurseryById(int branchId)
        {
            var branch = await branchRepository.GetByIdAsync(branchId);
            if (branch == null)
            {
                throw new Exception("Branch Nursery Not Found");
            }
            return branch;
        }

        public async Task<List<Student>> getBranchStudents(int branchId)
        {
            var branch = await branchRepository.GetBranchStudents(branchId);
            if (branch == null)
            {
                throw new Exception("Branch Nursery Not Found");
            }
            return branch.Students.ToList();
        }

        public Task<BranchNursery> UpdateBranchManager(int branchId, string managerId)
        {
            throw new NotImplementedException();
        }
    }
}
