using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Sportify.Domain.Entities;
using Sportify.Domain.Interface;
using Sportify.Domain.ServiceModels;
using Sportify.Infrastructure.Data.Context;
using Sportify.Infrastructure.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"),
                sqlOptions =>
                {
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorNumbersToAdd: null
                        );

                }
                ));
          
            //services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            //{
            //    //options.Password.RequireDigit = true;
            //    //options.Password.RequireLowercase = true;
            //    //options.Password.RequireUppercase = true;
            //    //options.User.RequireUniqueEmail = true;
            //    //options.Lockout.MaxFailedAccessAttempts = 5;
            //    //options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            //    //options.Lockout.AllowedForNewUsers = true;
            //})
            //      .AddEntityFrameworkStores<ApplicationDbContext>()
            //.AddDefaultTokenProviders();
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.Configure<EmailSettings>(configuration.GetSection("emailSettings"));

            return services;

        }
    }
}
