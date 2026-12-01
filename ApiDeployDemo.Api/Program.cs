using ApiDeployDemo.Application.Ports;
using ApiDeployDemo.Application.UseCases;
using ApiDeployDemo.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Application
builder.Services.AddScoped<SumNumbersUseCase>();
builder.Services.AddScoped<GetPersonByIdUseCase>();

// Infrastructure
var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "No se configuró DefaultConnection.");

builder.Services.AddScoped<IPersonRepository>(
    _ => new PostgresPersonRepository(connectionString));

var app = builder.Build();

// Swagger
app.UseSwagger();
app.UseSwaggerUI();

// Endpoint 1: Sumar
app.MapGet("/api/calculadora/sumar",
    (double numero1, double numero2,
     SumNumbersUseCase useCase) =>
    {
        var resultado = useCase.Execute(numero1, numero2);

        return Results.Ok(new
        {
            numero1,
            numero2,
            resultado
        });
    })
.WithName("SumarNumeros")
.WithTags("Calculadora");

// Endpoint 2: Obtener persona
app.MapGet("/api/personas/{id:int}",
    async (int id, GetPersonByIdUseCase useCase) =>
    {
        var persona = await useCase.ExecuteAsync(id);

        if (persona is null)
            return Results.NotFound(new
            {
                mensaje = "Persona no encontrada"
            });

        return Results.Ok(persona);
    })
.WithName("ObtenerPersona")
.WithTags("Personas");

app.Run();