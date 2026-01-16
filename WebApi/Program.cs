using Application.Mapping;
using Application.UseCases;
using Domain.Interfaces;
using Infraestructure.Data;
using Infraestructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

builder.Services.AddDbContext<AppDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("Connection"),
        b => b.MigrationsAssembly("Infraestructure")));

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// AutoMapper
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// Repositorios
builder.Services.AddScoped<IAutor, AutorRepository>();
builder.Services.AddScoped<ILibro, LibroRepository>();
builder.Services.AddScoped<IMascota, MascotaRepository>();
builder.Services.AddScoped<ITrabajadorRepository, TrabajadorRepository>();


// UseCases
builder.Services.AddScoped<CrearAutor>();
builder.Services.AddScoped<CrearLibro>();
builder.Services.AddScoped<CrearMascota>();
builder.Services.AddScoped<CrearTrabajador>();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();
