using Microsoft.Extensions.DependencyInjection;
using Prime_Children.Services.Abstract;
using Prime_Children.Services.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Services.Dependencies
{
    public static class ModulerServicesDependencies
    {
        public static IServiceCollection AddServicesDependencies(this IServiceCollection services)
        {
            services.AddScoped<IStudentServices,StudentServices>();
            services.AddScoped<ITeacherServices, TeacherServices>();
            services.AddScoped<IParentServices, ParentServices>();
            services.AddScoped<IHeadManagerServices, HeadManagerServices>();
            services.AddScoped<IManagerServices, ManagerServices>();
            services.AddScoped<IEmployeeServices, EmployeeServices>();
            services.AddScoped<IMainNurseryServices, MainNurseryServices>();
            services.AddScoped<IBranchNurseryServices, BranchNurseryServices>();
            services.AddScoped<ILoginServices, LoginServices>();
            services.AddScoped<IRoomServices,RoomServices>();
            return services;
        }
    }
}
