using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. Enregistrement des services de base
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Configuration de Swagger
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo 
    { 
        Title = "InterDataSoft API", 
        Version = "v1" 
    });
});

var app = builder.Build();

// 2. Configuration du pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        // En pointant vers /api/..., Swagger retrouve swagger.json à travers NGINX
        c.SwaggerEndpoint("/api/swagger/v1/swagger.json", "InterDataSoft API v1");
    });
}

app.UseRouting();

app.UseAuthorization();

app.MapControllers();

app.Run();