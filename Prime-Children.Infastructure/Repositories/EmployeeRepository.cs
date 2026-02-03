using Prime_Children.Data.Entity;
using Prime_Children.Infastructure.Abstract;
using Prime_Children_Infastructure.Data_Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Infastructure.Repositories
{
    public class EmployeeRepository : GenericRepositoryAsync<Employee>, IEmployeeRepository
    {
        public EmployeeRepository(PrimeChildrenDB context) : base(context)
        {
        }
    }
}
