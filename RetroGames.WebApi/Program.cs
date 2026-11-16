using DotNetEnv;
using RetroGames.WebApi.Configurations;
using RetroGames.WebApi.Middlewares;

Env.TraversePath().Load();
var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__Default") 
                       ?? throw new InvalidOperationException("Connection string não encontrada no .env");

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

InjecaoDependenciaConfig.RegistrarServicos(builder.Services, connectionString);

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();
app.MapControllers();

app.Run();
