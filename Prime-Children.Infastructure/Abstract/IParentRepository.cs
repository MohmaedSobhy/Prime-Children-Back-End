using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Infastructure.Abstract
{
    public interface IParentRepository : IGenericRepositoryAsync<Parent>
    {
        public  Task<Parent?> GetByIdAsync(string id);
    }
}
