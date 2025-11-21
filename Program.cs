using Areyes.BaseDedatos;
using AReyes.Services.Implementations;
using AReyes.Services.Interfaces;
using AReyes.Repositories.Implementations;
using AReyes.Repositories.Interfaces;
using MercadoPago.Config;  // Necesario para Mercado Pago
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient();

//TOKEN DE PRUEBA
MercadoPagoConfig.AccessToken = "APP_USR-3197564777341886-111819-8cc55247c9a031465af2739e35508fa1-2998107280";

// Add services to the container.

builder.Services.AddDbContext<AbarrotesReyesContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnectionString"))

.LogTo(Console.WriteLine, LogLevel.Information) 
           .EnableSensitiveDataLogging()

);
builder.Services.AddScoped<IEmpleadoService, EmpleadoService>();
builder.Services.AddScoped<IEmpleadoRepository, EmpleadoRepository>();
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddScoped<IProductoRepository, ProductoRepository>();
builder.Services.AddScoped<IProveedorService, ProveedorService>();
builder.Services.AddScoped<IProveedorRepository, ProveedorRepository>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<ILoginService, LoginService>();
builder.Services.AddScoped<IImagenService, ImagenService>();
builder.Services.AddHttpContextAccessor();

//MERCADO PAGO
builder.Services.AddScoped<IPagoService, PagoService>(); 
builder.Services.AddScoped<IPagoRepository, PagoRepository>();



builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();


builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();
app.UseCors();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAuthorization();
app.MapControllers();
app.Run();


// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.Run();

