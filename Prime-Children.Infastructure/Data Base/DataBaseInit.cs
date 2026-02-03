using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Prime_Children.Data.Entity;
using Prime_Children_Data.Entity;
using Prime_Children_Infastructure.Data_Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Infastructure.Data_Base
{
    internal class DataBaseInit
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<Person>>();
            var context = serviceProvider.GetRequiredService<PrimeChildrenDB>();

           
            string[] roleNames = { UserRoles.Admin, UserRoles.Manager, UserRoles.HeadManager, UserRoles.Teacher, UserRoles.Parent };

            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

           
            
        }
    }
}
