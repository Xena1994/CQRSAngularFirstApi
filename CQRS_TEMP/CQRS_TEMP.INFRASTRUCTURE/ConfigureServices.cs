using CQRS_TEMP.DOMAIN.Repository;
using CQRS_TEMP.INFRASTRUCTURE.Data;
using CQRS_TEMP.INFRASTRUCTURE.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS_TEMP.INFRASTRUCTURE
{
    public static class ConfigureServices
    {
        public static IServiceCollection AddInfraServices(this IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<BlogDbContext>(options =>
            {
                options.UseSqlServer(config.GetConnectionString("BlogDbContext") ?? throw new InvalidOperationException("Connectionstring 'BlogDbContext' not found"));
            });

            services.AddTransient<IBlogRepository, BlogRepository> ();

            return services;
        }
    }
}
