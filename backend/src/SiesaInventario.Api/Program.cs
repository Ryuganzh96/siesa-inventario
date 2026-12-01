using System.Text.Json.Serialization;
using SiesaInventario.Api.Errores;
using SiesaInventario.Aplicacion;
using SiesaInventario.Infraestructura;
using SiesaInventario.Infraestructura.Persistencia;

const string PoliticaFrontend = "frontend";

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AgregarAplicacion()
    .AgregarInfraestructura(builder.Configuration);

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ManejadorExcepciones>();
builder.Services.AddOpenApi();

var origenes = builder.Configuration.GetSection("Cors:OrigenesPermitidos").Get<string[]>() ?? [];
builder.Services.AddCors(o => o.AddPolicy(PoliticaFrontend, p => p.WithOrigins(origenes).AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

app.UseExceptionHandler();
app.UseCors(PoliticaFrontend);

app.MapOpenApi();
app.UseSwaggerUI(o => o.SwaggerEndpoint("/openapi/v1.json", "Siesa Inventario API"));
app.MapControllers();

if (app.Configuration.GetValue<bool>("BaseDatos:AplicarMigraciones"))
    await InicializadorBaseDatos.InicializarAsync(app.Services,
        app.Configuration.GetValue<bool>("BaseDatos:SembrarDatosDeEjemplo"));

app.Run();

/// <summary>Expuesta para las pruebas de integración (WebApplicationFactory).</summary>
public partial class Program;
