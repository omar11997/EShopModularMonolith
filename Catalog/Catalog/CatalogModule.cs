
using Catalog.Data.Seeder;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Behaviors;
using Shared.Data.Interceptors;
using Shared.Data.Seed;


namespace Catalog
{
    public static class CatalogModule
    {
        public static IServiceCollection AddCatalogModule(this IServiceCollection services,IConfiguration configuration)
        {
            // Register services specific to the Catalog module


            /////Application Services
            
            ////Data - InfraStructure Services

            var connectionString =  configuration.GetConnectionString("DataBase");

            services.AddScoped<ISaveChangesInterceptor, AuditableEntityInterceptor>();
            services.AddScoped<ISaveChangesInterceptor, DispatchDomainEventsInterceptor>();

            services.AddDbContext<CatalogDBContext>((serviceProvider, options) =>
            {
                options.UseNpgsql(connectionString);
                options.AddInterceptors(serviceProvider.GetServices<ISaveChangesInterceptor>());
            });

            services.AddScoped<IDataSeeder, CatalogDataSeeder>();

            return services;
        }
        public static IApplicationBuilder UseCatalogModule(this IApplicationBuilder app)
        {
            /////use the Catalog module's middleware or endpoints here
            
            //InitialDatabaseMigration(app).GetAwaiter().GetResult();

            /////Use Data & InfraStructure services
            app.UseMigration<CatalogDBContext>();
            return app;
        }
        //private static async Task InitialDatabaseMigration(IApplicationBuilder app)
        //{
        //    ///get the app scope to access the services
        //    using var scope = app.ApplicationServices.CreateScope();
        //    ///get the required service from the scope 
        //    var context = scope.ServiceProvider.GetRequiredService<CatalogDBContext>();
        //    ///apply migration to that scope
        //    await context.Database.MigrateAsync();

        //}
    }
}
