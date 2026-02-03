using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Prime_Children.Core.Errors_Exception;
using Prime_Children.Data.Entity;
using Prime_Children.Infastructure.Abstract;
using Prime_Children.Services.Abstract;
using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Services.Services
{
    public class HeadManagerServices : IHeadManagerServices
    {
     
        private readonly UserManager<Person> _userManager;

        public HeadManagerServices( UserManager<Person> userManager)
        {
            _userManager = userManager;
        }

        public async Task<Person> CreateHeadManager(HeadManager headManagerModel,string password)
        {
          
            bool checkPhoneExist = await _userManager.Users.AnyAsync(u => u.PhoneNumber == headManagerModel.PhoneNumber);

            if(checkPhoneExist)
            {
                throw new Exception("Phone number already exists.");
            }
           
            var result = await _userManager.CreateAsync(headManagerModel, password);
            if(!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                throw new ErrorListExceptions(errors);
            }

            await _userManager.AddToRoleAsync(headManagerModel, UserRoles.HeadManager);
         
            return headManagerModel;
        }

        public async Task<Person> DeleteHeadManager(string Id)
        {
            var user = await _userManager.FindByIdAsync(Id);

            if (user == null)
            {
                throw new Exception("Head Manager not found.");
            }

            var result = await _userManager.DeleteAsync(user);

            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                throw new ErrorListExceptions(errors);
            }

            return user;
        }

        public Task<List<Person>> GetAllHeadManager()
        {
           
            var headManagers = _userManager.GetUsersInRoleAsync(UserRoles.HeadManager).Result;
            return Task.FromResult(headManagers.ToList());
        }

        public async Task<Person> GetHeadManager(string Id)
        {
            var user = await _userManager.FindByIdAsync(Id);

            if (user == null)
            {
                throw new Exception("Head Manager not found.");
            }
            var isHeadManager = await _userManager.IsInRoleAsync(user, UserRoles.HeadManager);
            if (!isHeadManager)
            {
                throw new Exception("User is not a Head Manager.");
            }

            return user;
        }


    }
}
