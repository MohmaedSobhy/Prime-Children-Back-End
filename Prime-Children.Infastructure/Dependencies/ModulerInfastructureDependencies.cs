using Microsoft.Extensions.DependencyInjection;
using Prime_Children.Infastructure.Abstract;
using Prime_Children.Infastructure.Repositories;
using Prime_Children.Infastructure.repository;
using Prime_Children.Services.Abstract;
using Prime_Children.Services.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Infastructure.Dependencies
{
    public static class ModulerInfastructureDependencies{

        public static IServiceCollection AddInfastructureDependencies(this IServiceCollection services)
        {

            services.AddScoped<IStudentRepository, StudentRepository>();
            services.AddScoped<IParentRepository, ParentRepository>();
            services.AddScoped<ITeacherRepository, TeacherRepository>();
            services.AddScoped<IHeadManagerRepository,HeadManagerRepository>();
            services.AddScoped<IManagerRepository, ManagerRepository>();
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            services.AddScoped<IMainNurseryRepository, MainNurseryRepository>();
            services.AddScoped<IBranchNurseryRepository, BranchNurseryRepository>();
            services.AddScoped<IRoomRepository, RoomRepository>();
            services.AddScoped<IJwtTokenRepository, JwtTokenRepository>();
            return services;
        }
    }
}
