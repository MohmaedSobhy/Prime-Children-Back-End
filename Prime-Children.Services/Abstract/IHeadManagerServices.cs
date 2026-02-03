using Prime_Children.Data.Entity;
using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Services.Abstract
{
    public interface IHeadManagerServices
    {
        public Task<Person> CreateHeadManager(HeadManager headManagerModel,string password);
        public Task<Person> GetHeadManager(string Id);
        public Task<Person> DeleteHeadManager(string Id);
        public Task<List<Person>> GetAllHeadManager();
    }
}
