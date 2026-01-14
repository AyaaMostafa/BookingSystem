using Microsoft.Extensions.DependencyInjection;
using Sportify.Application.IService;
using Sportify.Application.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Application
{
    public static class DependencyInjection
    {


        public static IServiceCollection AddApplicationServices(this IServiceCollection services) {
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly()));
            services.AddAutoMapper(Assembly.GetExecutingAssembly());


            services.AddScoped<IApplicationUserService, ApplicationUserService>();
            return services;

        }

    }
}
