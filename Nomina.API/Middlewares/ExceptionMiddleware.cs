using System.Net;
using System.Text.Json;

namespace Nomina.API.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Intenta seguir con la petición (ir al controlador, luego a la lógica, etc.)
                await _next(context);
            }
            catch (Exception ex)
            {
                // Si algo falla en cualquier capa de abajo, cae aquí
                await HandleExceptionAsync(context, ex);
            }
        }
        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            // Decidimos el código HTTP según el tipo de error
            context.Response.StatusCode = exception switch
            {
                // Si la lógica lanzó error de sueldo, devolvemos 400 (Bad Request)
                ArgumentOutOfRangeException => (int)HttpStatusCode.BadRequest,
                // Cualquier otro error no mapeado devuelve 500
                _ => (int)HttpStatusCode.InternalServerError
            };
            var response = new
            {
                status = context.Response.StatusCode,
                error = exception.GetType().Name,
                mensaje = exception.Message
            };
            return context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}
