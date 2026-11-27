using Application.Interfaces;
using Application.Service;
using Domain.Repositories;
using Infra.Persistence;
using Infra.Repositories;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddCors(opt =>
{
    opt.AddPolicy("AllowFront", policy =>
    {
        policy.WithOrigins("http://localhost:5018").AllowAnyHeader().AllowAnyMethod();
    });
});

//connection string
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<EscolaDbContext>(opt => opt.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

//DI

builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ISenhaHasher, SenhaHasher>();
builder.Services.AddScoped<IAdminService, AdminService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseCors("AllowFront"); 

app.UseAuthorization();

app.MapControllers();

app.Run();
