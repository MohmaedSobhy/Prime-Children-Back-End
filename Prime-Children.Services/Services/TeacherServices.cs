using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Prime_Children.Core.Errors_Exception;
using Prime_Children.Data.Entity;
using Prime_Children.Infastructure.Abstract;
using Prime_Children.Infastructure.Repositories;
using Prime_Children.Services.Abstract;
using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Services.Services
{
    public class TeacherServices : ITeacherServices
    {
        
        private readonly UserManager<Person> _userManager;
       
        public TeacherServices( UserManager<Person> userManager)
        {
            _userManager = userManager;
        }

        public async Task<Person> CreateTeacher(Teacher teacher, string password)
        {

            bool checkPhoneExist = await _userManager.Users.AnyAsync(u => u.PhoneNumber == teacher.PhoneNumber);

            if (checkPhoneExist)
            {
                throw new Exception("Phone number already exists.");
            }
            
            var result = await _userManager.CreateAsync(teacher, password);
            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                throw new ErrorListExceptions(errors);
            }
            await _userManager.AddToRoleAsync(teacher, UserRoles.Teacher);
            return teacher;

        }

        public async Task<Person> DeleteTeacherId(string Id)
        {
            var user = await _userManager.FindByIdAsync(Id);
            if (user != null)
            {
                var result = await _userManager.DeleteAsync(user);
                if (!result.Succeeded)
                {
                    throw new Exception("Delete failed");
                }else
                {
                    return user;
                }
            }
            throw new Exception("Teacher Not Found");
        }

        public async Task<List<Person>> GetAllTeacher()
        {
            var teachers = _userManager.GetUsersInRoleAsync(UserRoles.Teacher).Result;
            return await Task.FromResult(teachers.ToList()); 
        }

        public async Task<List<Person>> GetAllTeacherByBranchNurseryId(int id)
        {
            var teachers = await _userManager.GetUsersInRoleAsync(UserRoles.Teacher);
            var filteredTeachers = teachers
                .Where(t => t.BranchNurseryId == id)
                .ToList();

            return filteredTeachers;
        }

        public Task<List<Person>> GetAllTeacherByMainNurseryId(int id)
        {
            //TODO : Implement this method
            throw new NotImplementedException();
        }

        public async Task<Person> GetTeacherById(string Id)
        {
            var user = await _userManager.FindByIdAsync(Id);

            if (user == null)
            {
                throw new Exception("Teacher not found.");
            }
            var isHeadManager = await _userManager.IsInRoleAsync(user, UserRoles.Teacher);
            if (!isHeadManager)
            {
                throw new Exception("User is not a Teahcer.");
            }
            return user;
        }
    }
}
