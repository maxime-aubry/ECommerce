using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Shared.DependencyInjection;
using Shared.Repositories.Redis;

namespace Basket.Infrastructure
{
    public static class DependencyInjection
    {
        public static void AddInfrastructure(this WebApplicationBuilder builder)
        {
            builder.Services.AddMarkedServices(typeof(DependencyInjection).Assembly);

            // Redis
            builder.Services.Configure<RedisSettings>(builder.Configuration.GetSection("CacheSettings"));

            builder.Services.AddStackExchangeRedisCache((RedisCacheOptions options) =>
            {
                options.Configuration = builder.Configuration.GetSection("CacheSettings").GetValue<string>("ConnectionString");
            });
        }
    }
}
