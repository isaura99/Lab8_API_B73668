using Lab8_B73668.Data;
using Lab8_B73668.Middleware;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

const string PoliticaCorsAngular = "PermitirAngular";
const string NombreCadenaConexion = "DefaultConnection";
const string NombreHeaderApiKey = "X-Api-Key";
const string IdEsquemaSeguridad = "ApiKey";
const string TituloApi = "Lab8 B73668 API";
const string VersionApi = "v1";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(opciones =>
    opciones.UseSqlServer(builder.Configuration.GetConnectionString(NombreCadenaConexion)));

builder.Services.AddCors(opciones =>
{
    opciones.AddPolicy(PoliticaCorsAngular, politica =>
        politica.AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader());
});

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(ConfigurarSwagger);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors(PoliticaCorsAngular);
app.UseMiddleware<ApiKeyMiddleware>();
app.UseAuthorization();
app.MapControllers();

app.Run();

static void ConfigurarSwagger(SwaggerGenOptions opciones)
{
    opciones.SwaggerDoc(VersionApi, new OpenApiInfo
    {
        Title = TituloApi,
        Version = VersionApi
    });

    var esquemaApiKey = new OpenApiSecurityScheme
    {
        Name = NombreHeaderApiKey,
        Type = SecuritySchemeType.ApiKey,
        In = ParameterLocation.Header,
        Description = "Ingrese la API Key configurada en appsettings.json"
    };

    opciones.AddSecurityDefinition(IdEsquemaSeguridad, esquemaApiKey);

    opciones.AddSecurityRequirement(documento => new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecuritySchemeReference(IdEsquemaSeguridad, documento, null),
            new List<string>()
        }
    });
}
