using Catalog.Infrastructure.Settings;
using Microsoft.AspNetCore.Builder;
using Catalog.Infrastructure.Data;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Shared.DependencyInjection;

namespace Catalog.Infrastructure
{
    public static class DependencyInjection
    {
        public static void AddInfrastructure(this WebApplicationBuilder builder)
        {
            BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
            BsonSerializer.RegisterSerializer(new DateTimeOffsetSerializer(BsonType.String));

            builder.Services.AddMarkedServices(typeof(DependencyInjection).Assembly);

            // Bind strongly-typed settings
            builder.Services.Configure<DatabaseSettings>(builder.Configuration.GetSection("DatabaseSettings"));

            // Register MongoClient as singleton
            builder.Services.AddSingleton<IMongoClient>((IServiceProvider serviceProvider) =>
            {
                DatabaseSettings? settings = serviceProvider.GetRequiredService<IOptions<DatabaseSettings>>().Value;
                return new MongoClient(settings.ConnectionString);
            });
        }

        public static async Task UseInfrastructureAsync(this WebApplication app)
        {
            using (IServiceScope scope = app.Services.CreateScope())
            {
                IOptions<DatabaseSettings> options = scope.ServiceProvider.GetRequiredService<IOptions<DatabaseSettings>>();
                IMongoClient client = scope.ServiceProvider.GetRequiredService<IMongoClient>();
                await DatabaseSeeder.SeedAsync(client, options);
            }
        }
    }
}
