using BoticaOnlineAPI.Data;
using BoticaOnlineAPI.Repositories; 
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

var builder = WebApplication.CreateBuilder(args);




builder.Services.AddControllers()
    .AddNewtonsoftJson(); 

// 1. Configuración de MySQL y EF Core
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<BoticaDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// 2. Registrar Repositorios (Inyección de Dependencia)
builder.Services.AddScoped<IProductoRepository, ProductoRepository>(); 

// 3. Configuración de Swagger/OpenAPI (Documentación)
builder.Services.AddEndpointsApiExplorer(); // Necesario para Swagger
builder.Services.AddSwaggerGen(); // Agrega la generación de Swagger


// 2. Registrar Repositorios (Inyección de Dependencia)
builder.Services.AddScoped<IProductoRepository, ProductoRepository>();
builder.Services.AddScoped<IClienteRepository, ClienteRepository>(); 
// 2. Registrar Repositorios (Inyección de Dependencia)
builder.Services.AddScoped<IProductoRepository, ProductoRepository>(); 
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IPedidoRepository, PedidoRepository>(); 
builder.Services.AddScoped<IPrescripcionRepository, PrescripcionRepository>(); 

var app = builder.Build();




if (app.Environment.IsDevelopment())
{
    
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();


app.MapControllers();

app.Run();