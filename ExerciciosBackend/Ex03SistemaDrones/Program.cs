using Ex03SistemaDrones.Data;
using Ex03SistemaDrones.Interfaces;
using Ex03SistemaDrones.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddScoped<IDroneService, DroneService>();
builder.Services.AddDbContext<AppDbContext>(options =>
{
    // criando uma conexão com o banco de dados obtendo as informações que contém no connection string
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
});

/*
builder.Services.AddCors(options =>
{
    var frontendOrigins = new[]
    {
        "http://127.0.0.1:5500",
        "http://localhost:5500"
    };

    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(frontendOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
*/
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseStaticFiles();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();