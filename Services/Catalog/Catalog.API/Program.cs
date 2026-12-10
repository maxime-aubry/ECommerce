using Catalog.API;
using Catalog.Application;
using Catalog.Infrastructure;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.AddApi();
builder.AddApplication(typeof(Program).Assembly);
builder.AddInfrastructure();

WebApplication app = builder.Build();

await app.UseInfrastructureAsync();
app.UseApi();
app.Run();
