using Prime_Children.Data.Entity;
using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Services.Abstract
{
    public interface IParentServices
    {
        public Task<Person> CreateParent(Parent parent, string password);
        public Task<Person> GetParentById(string Id);
        public Task<Person> DeleteParentId(string Id);
        public Task<List<Person>> GetAllParent();
        public Task<List<Person>> GetAllParentsByMainNurseryId(int id);
        public Task<List<Person>> GetAllParentByBranchNurseryId(int id);
    }
}
