using Microsoft.EntityFrameworkCore;
using FluentValidation;
using GestaoEvento.Application.Validators;
using GestaoEvento.Infrastructure.Data;
using GestaoEvento.Application.Validators;
using GestaoEvento.Application.Services;
using GestaoEvento.Application.Interfaces;
using GestaoEvento.Infrastructure.Repositories;
using GestaoEvento.Domain.Interfaces;


var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<GestaoEvento.Infrastructure.Data.ApplicationDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString),
        b => b.MigrationsAssembly("GestaoEvento.Infrastructure") 
    ));

builder.Services.AddScoped<IEventoService, EventoService>();
builder.Services.AddScoped<IEventoRepository, EventoRepository>();
builder.Services.AddScoped<IParticipanteRepository, ParticipanteRepository>();
builder.Services.AddScoped<IParticipanteService, ParticipanteService>();


builder.Services.AddValidatorsFromAssemblyContaining<EventoValidator>();
// Add services to the container.

builder.Services.AddControllers();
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
