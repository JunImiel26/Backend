using Cinema.Aplicattion.Interface.Repository;
using Cinema.Aplicattion.Interface.Service;
using Cinema.Aplicattion.Mappings;
using Cinema.Infrastucture.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using AutoMapper;
using Cinema.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);

//cargar variables de entorno desde el archivo .env
DotNetEnv.Env.Load();
builder.Configuration.AddEnvironmentVariables();

//leer las variables de entorno
var host = Environment.GetEnvironmentVariable("HOST");
var port = Environment.GetEnvironmentVariable("PORT");
var database = Environment.GetEnvironmentVariable("DATABASE");
var user = Environment.GetEnvironmentVariable("USER");
var password = Environment.GetEnvironmentVariable("PASSWORD");

//validar las variables de entorno
var variablesFaltantes = new List<string>();
if (string.IsNullOrEmpty(host)) variablesFaltantes.Add("HOST");
if (string.IsNullOrEmpty(port)) variablesFaltantes.Add("PORT");
if (string.IsNullOrEmpty(database)) variablesFaltantes.Add("DATABASE");
if (string.IsNullOrEmpty(user)) variablesFaltantes.Add("USER");

if (variablesFaltantes.Any())
{
    throw new Exception($"Faltan las siguientes variables de entorno: {string.Join(", ", variablesFaltantes)}");
}

//construir la cadena de conexión
var connectionString =
    $"Host={host};" +
    $"Port={port};" +
    $"Database={database};" +
    $"Username={user};" +
    $"Password={password}";

//registrar el contexto de la base de datos con la cadena de conexión
builder.Services.AddDbContext<Cinema.Infrastucture.Data.ApplicationDbContext>(options =>
{
    options.UseNpgsql(connectionString);
});

//registrar repositorios con sus interfaces
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<IPeliculaRepository, PeliculaRepository>();

//registrar servicios con sus interfaces
builder.Services.AddScoped<ICategoriaService, Categoriaservice>();
builder.Services.AddScoped<IPeliculaService, PeliculaService>();

//registrar automapper
builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile).Assembly);

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Registrar Swagger antes de Build
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

//registrar middleware para manejar excepciones globalesss
app.UseMiddleware<ExceptionMiddleware>();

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
