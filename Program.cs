using SimpleUserApi.Middleware;
using SimpleUserApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddSingleton<UserRepository>();
builder.Services.AddControllers();

var app = builder.Build();

// Use middleware
app.UseRequestLogging();

app.MapControllers();
app.Run();
