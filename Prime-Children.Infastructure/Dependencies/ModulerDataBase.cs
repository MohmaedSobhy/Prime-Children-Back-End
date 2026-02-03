using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Prime_Children_Infastructure.Data_Base;

namespace Prime_Children_API.Extensions
{
    public static class ModulerDataBase
    {
        public static void DataBaseConfigure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<PrimeChildrenDB>(options =>
                    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            
        }
    }
}
