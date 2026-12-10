using FastEndpoints;
using FastEndpoints.Swagger;

namespace Catalog.API
{
    public static class DependencyInjection
    {
        public static void AddApi(this WebApplicationBuilder builder)
        {
            builder.Services.AddFastEndpoints();
            builder.Services.AddControllers();
            builder.Services.AddOpenApi();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.SwaggerDocument();
        }

        public static void UseApi(this WebApplication app)
        {
            app.UseFastEndpoints();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseSwaggerGen();
            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();
        }
    }
}
