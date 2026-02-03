using Ado.Dapper.Api.Interfaces;
using Ado.Dapper.Api.Middlewares;
using Ado.Dapper.Api.Services;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
services.AddControllers();
services.AddScoped<IProductService, ProductService>();

var app = builder.Build();
app.UseMiddleware<GlobalExceptionHandler>();
app.MapControllers();
app.Run();