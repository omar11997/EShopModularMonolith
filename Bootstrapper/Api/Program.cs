using Keycloak.AuthServices.Authentication;
using Shared.Messaging.Extensions;

namespace Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Host.UseSerilog((context, config) =>
            {
                config.ReadFrom.Configuration(context.Configuration);
            });

            ////Add services to the container.

            ////common services : Carter, MediatR, FluentValidation 

            var catalogAssembly = typeof(CatalogModule).Assembly;
            var basketAssembly = typeof(BasketModule).Assembly;
            var orderingAssembly = typeof(OrderingModule).Assembly;

            builder.Services.AddCarterWithAssimbles(catalogAssembly,basketAssembly, orderingAssembly);

            builder.Services.AddMediatRWithAssemblies(catalogAssembly, basketAssembly, orderingAssembly);

            builder.Services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = builder.Configuration.GetConnectionString("Redis");
            });

            builder.Services.AddMassTransitWithAssemblies(builder.Configuration,catalogAssembly, basketAssembly, orderingAssembly);

            ///Module Specific Services
            builder.Services
                .AddCatalogModule(builder.Configuration)
                .AddBasketModule(builder.Configuration)
                .AddOrderingModule(builder.Configuration);

            builder.Services.AddExceptionHandler<CustomExceptionHandler>();

            builder.Services.AddKeycloakWebApiAuthentication(builder.Configuration);
            builder.Services.AddAuthorization();

            var app = builder.Build();

            ///// Configure the HTTP request pipeline.

            app.MapCarter();
            app.UseSerilogRequestLogging();
            app.UseExceptionHandler(options => { });
            app.UseAuthentication();
            app.UseAuthorization();

            app
                .UseCatalogModule()
                .UseOrderingModule()
                .UseBasketModule();

            
           
            app.Run();
        }
    }
}
