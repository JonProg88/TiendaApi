using TiendaApi.Models;
using TiendaApi.Bussiness;
using Microsoft.EntityFrameworkCore;
using TiendaApi.Bussiness.Interfaces;
using TiendaApi.Bussiness.Implements;
using TiendaApi.Data;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

/// DbContext con la cadena de conexion
//builder.Services.AddDbContext<AppDbContext>(opts =>
//  opts.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


/// 1) Registrar el servicio en el contenedor(aqui: vida util Scoped que se agrega la Interfaz y la implementacion)
builder.Services.AddScoped<IProductService, ImpProductServices>();


// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();





var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
