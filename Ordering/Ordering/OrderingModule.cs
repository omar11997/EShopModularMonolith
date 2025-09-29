using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Ordering.Data;
using Shared.Data.Interceptors;
using Shared.Data;

namespace Ordering
{
    public static  class OrderingModule
    {
        public static IServiceCollection AddOrderingModule(this IServiceCollection services, IConfiguration configuration)
        {
            // Register services specific to the Catalog module


            // Add any other necessary services or configurations here
            var connectionString = configuration.GetConnectionString("DataBase");

            services.AddScoped<ISaveChangesInterceptor, AuditableEntityInterceptor>();
            services.AddScoped<ISaveChangesInterceptor, DispatchDomainEventsInterceptor>();

            services.AddDbContext<OrderDbContext>((serviceProvider, options) =>
            {
                options.UseNpgsql(connectionString);
                options.AddInterceptors(serviceProvider.GetServices<ISaveChangesInterceptor>());
            });

            

            return services;
        }
        public static IApplicationBuilder UseOrderingModule(this IApplicationBuilder app)
        {
            /////register the Ordering module's middleware or endpoints here
            //app.UseApplicationServices()
            //    .UseInfrastructereServices()
            //    .UseApiServices();

            app.UseMigration<OrderDbContext>();

            return app;
        }
    }
}
