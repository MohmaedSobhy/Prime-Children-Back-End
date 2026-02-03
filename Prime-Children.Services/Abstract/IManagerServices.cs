using Prime_Children.Data.Entity;
using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Services.Abstract
{
    public interface IManagerServices
    {

        public Task<Person> CreateManager(Manager manager, string password);
        public Task<Person> GetManagerById(string Id);
        public Task<Person> DeleteManagerId(string Id);
        
    }
}
