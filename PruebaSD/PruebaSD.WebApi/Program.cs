using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using PruebaSD.Common.Configurations;
using PruebaSD.Configurations.ServiceCollection;
using PruebaSD.DataAccess.Data;
using PruebaSD.WebApi.Middleware;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, ct) =>
    {
        document.Info = new OpenApiInfo
        {
            Title = "PruebaDS WEB API",
            Version = "v1",
            Description = "Documentación oficial de la API"
        };
        return Task.CompletedTask;
    });
});
//Registrar soporte para IGenericOptionsService<>
builder.Services.AddPruebaSDOptionsCore();

builder.Services.BindOptions<DbOptions>(builder.Configuration, "ConnectionStrings");

builder.Services.AddOutputCache(opciones =>
{
    opciones.AddPolicy("corto", p => p.Expire(TimeSpan.FromSeconds(60)));
    opciones.AddPolicy("mediano", p => p.Expire(TimeSpan.FromMinutes(5)));
    opciones.AddPolicy("largo", p => p.Expire(TimeSpan.FromHours(1)));
});

// Definir orígenes permitidos
var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", policy =>
    {
        policy.WithOrigins(allowedOrigins!)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

//Crear BD y aplicar migraciones si es necesario
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

// Llamar al seeder
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DbInitializer.Seed(context);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapScalarApiReference("/scalar/v1", options =>
    {
        options.Title = "PruebaDS WEB API";
        options.Theme = ScalarTheme.Laserwave;
        options.Layout = ScalarLayout.Modern;
        options.HideClientButton = true;
        options.WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseErrorHandler();
app.UseCors("CorsPolicy");
app.UseOutputCache();

app.MapControllers();

app.MapGet("/", () => Results.Redirect("/scalar/v1"))
   .ExcludeFromDescription();

app.Run();