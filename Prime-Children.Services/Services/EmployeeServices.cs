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
    public class EmployeeServices : IEmployeeServices
    {
        private readonly IEmployeeRepository repository;
        private readonly UserManager<Person> _userManager;

        public EmployeeServices(IEmployeeRepository repository, UserManager<Person> userManager)
        {
            this.repository = repository;
            _userManager = userManager;
        }

        public async Task<Person> CreateEmployee(Employee user, string password)
        {
            bool checkPhoneExist = await _userManager.Users.AnyAsync(u => u.PhoneNumber == user.PhoneNumber);

            if (checkPhoneExist)
            {
                throw new Exception("Phone number already exists.");
            }
            var result = await _userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                throw new ErrorListExceptions(errors);
            }
            await _userManager.AddToRoleAsync(user, UserRoles.Employee);
            return user;

        }

        public async Task<Person> DeleteEmployee(string Id)
        {
            var user = await _userManager.FindByIdAsync(Id);

            if (user == null)
            {
                throw new Exception("Employee not found.");
            }

            var result = await _userManager.DeleteAsync(user);

            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                throw new ErrorListExceptions(errors);
            }

            return user;
        }

        public Task<List<Person>> GetAllEmployee()
        {
            var userDataEntry = _userManager.GetUsersInRoleAsync(UserRoles.Employee).Result;
            return Task.FromResult(userDataEntry.ToList());
        }

        public async Task<Person> GetEmployeeById(string Id)
        {
            var user = await _userManager.FindByIdAsync(Id);

            if (user == null)
            {
                throw new Exception("Employee not found.");
            }
            var isUser = await _userManager.IsInRoleAsync(user, UserRoles.Employee);
            if (!isUser)
            {
                throw new Exception("User is not a Employee");
            }

            return user;
        }
    }
}
