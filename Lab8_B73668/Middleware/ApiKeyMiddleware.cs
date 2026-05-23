using Microsoft.Extensions.Primitives;

namespace Lab8_B73668.Middleware;

public class ApiKeyMiddleware
{
    private const string NombreHeaderApiKey = "X-Api-Key";
    private const string LlaveConfiguracionApiKey = "ApiKey";
    private const string PrefijoRutaApi = "/api";
    private const string MensajeNoAutorizado = "API Key invalida o ausente.";

    private readonly RequestDelegate _siguiente;
    private readonly string _llaveEsperada;

    public ApiKeyMiddleware(RequestDelegate siguiente, IConfiguration configuracion)
    {
        _siguiente = siguiente;
        _llaveEsperada = configuracion[LlaveConfiguracionApiKey] ?? string.Empty;
    }

    public async Task InvokeAsync(HttpContext contexto)
    {
        // Las rutas que no son del API (por ejemplo Swagger UI) no requieren la llave;
        // solo se protegen los endpoints bajo /api.
        if (!RutaRequiereLlave(contexto.Request.Path))
        {
            await _siguiente(contexto);
            return;
        }

        if (!LlaveValida(contexto.Request.Headers))
        {
            contexto.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await contexto.Response.WriteAsync(MensajeNoAutorizado);
            return;
        }

        await _siguiente(contexto);
    }

    private static bool RutaRequiereLlave(PathString ruta) =>
        ruta.StartsWithSegments(PrefijoRutaApi, StringComparison.OrdinalIgnoreCase);

    private bool LlaveValida(IHeaderDictionary headers)
    {
        if (!headers.TryGetValue(NombreHeaderApiKey, out StringValues llaveRecibida))
        {
            return false;
        }

        return string.Equals(llaveRecibida.ToString(), _llaveEsperada, StringComparison.Ordinal);
    }
}
