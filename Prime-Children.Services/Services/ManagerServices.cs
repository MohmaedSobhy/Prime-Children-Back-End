using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Prime_Children.Core.Errors_Exception;
using Prime_Children.Data.Entity;
using Prime_Children.Services.Abstract;
using Prime_Children_Data.Entity;


namespace Prime_Children.Services.Services
{
    public class ManagerServices : IManagerServices
    {
        private readonly UserManager<Person> _userManager;
        public ManagerServices(UserManager<Person> userManager)
        {
            _userManager = userManager;
        }

        public async Task<Person> CreateManager(Manager manager, string password)
        {
            bool checkPhoneExist = await _userManager.Users.AnyAsync(u => u.PhoneNumber == manager.PhoneNumber);

            if (checkPhoneExist)
            {
                throw new Exception("Phone number already exists.");
            }
            //bool ssidExist = await _userManager.Users.AnyAsync(u => u.SSID == manager.SSID);
            //if (ssidExist)
            //{
            //    throw new Exception("Enter Valid SSID");
            //}
            var result = await _userManager.CreateAsync(manager, password);
            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                throw new ErrorListExceptions(errors);
            }
            await _userManager.AddToRoleAsync(manager, UserRoles.Manager);
            return manager;
        }

        public  async Task<Person> DeleteManagerId(string Id)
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
            throw new Exception("Manager Not Found");
        }

        public async Task<List<Person>> GetAllManagers()
        {
            var managers = _userManager.GetUsersInRoleAsync(UserRoles.Manager).Result;
            return await Task.FromResult(managers.ToList());
        }

        public async Task<Person> GetManagerById(string Id)
        {
            var user = await _userManager.FindByIdAsync(Id);

            if (user == null)
            {
                throw new Exception("Manager not found.");
            }
            var isHeadManager = await _userManager.IsInRoleAsync(user, UserRoles.Manager);
            if (!isHeadManager)
            {
                throw new Exception("User is not a Manager.");
            }
            return user;
        }
    }
}
