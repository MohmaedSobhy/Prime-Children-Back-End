using Prime_Children.Data.Entity;
using Prime_Children.Infastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Infastructure.Abstract
{
    public interface IEmployeeRepository : IGenericRepositoryAsync<Employee>
    {
    }
}
