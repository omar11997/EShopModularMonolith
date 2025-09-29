
using Basket.Basket.Features.Processors;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Data;
using Shared.Data.Interceptors;

namespace Basket
{
    public static class BasketModule
    {
        public static IServiceCollection AddBasketModule(this IServiceCollection services, IConfiguration configuration)
        {
            // Register services specific to the Catalog module
            //1) Api Endpoint Services

            //2) Application Use Case Services

            services.AddScoped<IBasketRepository, BasketRepository>();
            services.Decorate<IBasketRepository, CachedBasketRepository>();
            ///Data & InfraStructure Services

            var connectionString = configuration.GetConnectionString("DataBase");

            services.AddScoped<ISaveChangesInterceptor, AuditableEntityInterceptor>();
            services.AddScoped<ISaveChangesInterceptor, DispatchDomainEventsInterceptor>();

            services.AddDbContext<BasketDbContext>((serviceProvider, options) =>
            {
                options.UseNpgsql(connectionString);
                options.AddInterceptors(serviceProvider.GetServices<ISaveChangesInterceptor>());
            });

            // Add any other necessary services or configurations here
            services.AddHostedService<OutboxProcessor>();

            return services;
        }
        public static IApplicationBuilder UseBasketModule(this IApplicationBuilder app)
        {
            /////register the Basket module's middleware or endpoints here
            //app.UseApplicationServices()
            //    .UseInfrastructereServices()
            //    .UseApiServices();

            /////Use Data & InfraStructure services
            app.UseMigration<BasketDbContext>();

            return app;
        }
    }
}
