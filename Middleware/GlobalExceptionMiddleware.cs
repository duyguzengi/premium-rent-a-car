using System.Net;

namespace MvcMimarisi.Middleware;

/// <summary>
/// Yakalanmamis sunucu hatalarini guvenli sekilde loglar ve kullaniciya genel hata sayfasina yonlendirir.
/// Juri sorusu: "Neden middleware?" -> Tum pipeline'i tek noktadan sarar; controller disi hatalari da yakalar.
/// </summary>
public class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Islenmeyen hata: {Path}", context.Request.Path);
            if (context.Response.HasStarted)
            {
                throw;
            }

            context.Response.Clear();
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.Redirect("/Home/Error?traceId=" + Uri.EscapeDataString(context.TraceIdentifier));
        }
    }
}
