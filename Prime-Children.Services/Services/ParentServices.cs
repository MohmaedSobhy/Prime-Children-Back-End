using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Prime_Children.Data.Entity;
using Prime_Children.Services.Abstract;
using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Services.Services
{
    public class ParentServices : IParentServices
    {
        private readonly UserManager<Person> _userManager;

        public ParentServices(UserManager<Person> userManager)
        {
            _userManager = userManager;
        }


        public async Task<Person> CreateParent(Parent parent, string password)
        {
            var phoneExists = await _userManager.Users
               .AnyAsync(u => u.PhoneNumber == parent.PhoneNumber);

            if (phoneExists)
                throw new Exception("Phone number already exists.");

            var result = await _userManager.CreateAsync(parent, password);

            if (!result.Succeeded)
                throw new Exception(string.Join(", ",
                    result.Errors.Select(e => e.Description)));

            
            await _userManager.AddToRoleAsync(parent, UserRoles.Parent);
            return parent;

        }

        public async Task<Person> DeleteParentId(string Id)
        {
            var user = await _userManager.FindByIdAsync(Id);
            if (user != null)
            {
                var result = await _userManager.DeleteAsync(user);
                if (!result.Succeeded)
                {
                    throw new Exception("Delete failed");
                }
                else
                {
                    return user;
                }
            }
            throw new Exception("Parent Not Found");
        }

        public Task<List<Person>> GetAllParent()
        {
            throw new NotImplementedException();
        }

        public async Task<List<Person>> GetAllParentByBranchNurseryId(int id)
        {
           return  await _userManager.Users
                        .OfType<Parent>()
                        .Where(p => p.BranchNurseryId == id)
                        .Cast<Person>()
                        .ToListAsync();
        }

        public Task<List<Person>> GetAllParentsByMainNurseryId(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<Person> GetParentById(string Id)
        {
            var parent = await _userManager.Users
                  .FirstOrDefaultAsync(p => p.Id == Id);

            if (parent == null)
                throw new Exception("User not found");

            var isHeadManager = await _userManager.IsInRoleAsync(parent, UserRoles.Parent);
            if (!isHeadManager)
            {
                throw new Exception("User is not Found");
            }

            return parent;
        }
    }
}
