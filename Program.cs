using Microsoft.EntityFrameworkCore;
using SignalR_API.Data;
using SignalR_API.Hubs;


var builder = WebApplication.CreateBuilder(args);

// CORS for your Angular app (adjust origin/port as needed)
builder.Services.AddCors(options =>
{
    options.AddPolicy("ng", p => p
        .WithOrigins("http://localhost:4200")
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials());
});

builder.Services.AddControllers();
builder.Services.AddSignalR();

builder.Services.AddDbContext<AppDb>(opts =>
    opts.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

app.UseRouting();

app.UseCors("ng");

app.MapControllers();
app.MapHub<NotificationsHub>("/hubs/notifications");

app.Run();
