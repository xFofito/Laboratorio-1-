
using Vehiculos.BL;
using Vehiculos.DataAccess;
using Vehiculos.DataAccess.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Registro de servicios para el Laboratorio 2
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Inyección de dependencias (Cumple con el criterio de desacoplamiento)
builder.Services.AddSingleton<IVehiculoRepository, VehiculoRepository>();
builder.Services.AddScoped<VehiculoLogic>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();