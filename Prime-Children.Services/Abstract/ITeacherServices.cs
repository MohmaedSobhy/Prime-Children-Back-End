using Prime_Children.Data.Entity;
using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Services.Abstract
{
    public interface ITeacherServices
    {
        public Task<Person> CreateTeacher(Teacher teacher, string password);
        public Task<Person> GetTeacherById(string Id);
        public Task<Person> DeleteTeacherId(string Id);
        public Task<List<Person>> GetAllTeacher();
        public Task<List<Person>> GetAllTeacherByMainNurseryId(int id);
        public Task<List<Person>> GetAllTeacherByBranchNurseryId(int id);
    }
}
