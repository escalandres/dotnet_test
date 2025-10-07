using Scalar.AspNetCore;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddControllersWithViews();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(
        options => 
        options.WithTitle("Api de prueba")
        .WithTheme(ScalarTheme.DeepSpace)
        .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.Http));
}

app.UseHttpsRedirection();

// Habilitar archivos estáticos desde wwwroot
app.UseStaticFiles();

// Configurar página por defecto
app.UseDefaultFiles(); // Busca index.html automáticamente

app.UseAuthorization();
app.MapControllers();

app.Run();