using Basket.API;
using Basket.Application;
using Basket.Infrastructure;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.AddApi();
builder.AddApplication(typeof(Program).Assembly);
builder.AddInfrastructure();

WebApplication app = builder.Build();
app.UseApi();
app.Run();
