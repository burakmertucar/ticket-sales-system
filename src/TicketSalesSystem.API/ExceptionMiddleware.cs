using System.Text.Json;
using TicketSalesSystem.Application;

namespace TicketSalesSystem.API;

public static class ExceptionMiddleware
{
    public static void UseApplicationExceptions(this WebApplication app)
    {
        app.Use(async (context, next) =>
        {
            try
            {
                await next();
            }
            catch (AppException ex)
            {
                context.Response.StatusCode = ex.StatusCode;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(JsonSerializer.Serialize(new { message = ex.Message }));
            }
        });
    }
}
