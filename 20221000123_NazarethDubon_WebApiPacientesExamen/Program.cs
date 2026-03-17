using Microsoft.EntityFrameworkCore;
using _20221000123_NazarethDubon_WebApiPacientesExamen.Data;
using _20221000123_NazarethDubon_WebApiPacientesExamen.Repositories;
using _20221000123_NazarethDubon_WebApiPacientesExamen.Services;

var builder = WebApplication.CreateBuilder(args);

// Cadena de conexión
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Inyección de dependencias
builder.Services.AddScoped<IPacienteRepository, PacienteRepository>();
builder.Services.AddScoped<IPacienteService, PacienteService>();
builder.Services.AddScoped<PacienteDomainService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();