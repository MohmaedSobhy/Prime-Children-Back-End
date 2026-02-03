using Microsoft.EntityFrameworkCore;
using Prime_Children.Infastructure.Abstract;
using Prime_Children_Data.Entity;
using Prime_Children_Infastructure.Data_Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Infastructure.Repositories
{
    public class ParentRepository : GenericRepositoryAsync<Parent>,IParentRepository
     {
        public ParentRepository(PrimeChildrenDB context) : base(context)
        {
        }

        public async Task<Parent?> GetByIdAsync(string id)
        {
            return await _context.Persons.OfType<Parent>()
                .FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}
