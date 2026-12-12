using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Shared.DependencyInjection;
using System.Reflection;

namespace Basket.Application
{
    public static class DependencyInjection
    {
        public static void AddApplication(this WebApplicationBuilder builder, params Assembly[] additionalAssemblies)
        {
            builder.Services.AddMarkedServices(typeof(DependencyInjection).Assembly);

            builder.Services.AddMediatR(config => config.RegisterServicesFromAssemblies(
                [typeof(DependencyInjection).Assembly, .. additionalAssemblies]));
        }
    }
}
