using Prime_Children.Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Infastructure.Abstract
{
    public interface IMainNurseryRepository : IGenericRepositoryAsync<MainNursery>
    {
      public  Task<MainNursery?> GetMainNurseryByHeadManagerIdAsync(string managerId);
    }
}
