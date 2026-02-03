using Prime_Children.Data.Entity;
using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Services.Abstract
{
    public interface IEmployeeServices
    {
        public Task<Person> CreateEmployee(Employee user, string password);
        public Task<Person> GetEmployeeById(string Id);
        public Task<Person> DeleteEmployee(string Id);
        public Task<List<Person>> GetAllEmployee();
    }
}
