using Carter;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Shared.Extensions
{
    public static class  CarterExtensions
    {
        public static IServiceCollection AddCarterWithAssimbles(this IServiceCollection services, params Assembly[] assemblies)
        {
            services.AddCarter(configurator: config =>
            {
                foreach (var assembly in assemblies)
                {
                    var module = assembly.GetTypes().Where(type => type.IsAssignableTo(typeof(ICarterModule))).ToArray();

                    config.WithModules(module);
                }
            });

            return services;
        } 
    }
}
