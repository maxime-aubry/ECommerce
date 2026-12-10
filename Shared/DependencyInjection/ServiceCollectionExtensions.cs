using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Shared.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddMarkedServices(
            this IServiceCollection services,
            params Assembly[] assemblies)
        {
            return services.Scan(scan => scan
                .FromAssemblies(assemblies)

                .AddClasses(classes => classes.AssignableTo<IScopedService>())
                    .AsMatchingInterface()
                    .WithScopedLifetime()

                .AddClasses(classes => classes.AssignableTo<ITransientService>())
                    .AsMatchingInterface()
                    .WithTransientLifetime()

                .AddClasses(classes => classes.AssignableTo<ISingletonService>())
                    .AsMatchingInterface()
                    .WithSingletonLifetime()
            );
        }
    }
}
