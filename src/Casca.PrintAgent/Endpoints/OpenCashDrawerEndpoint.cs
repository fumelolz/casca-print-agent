using Casca.PrintAgent.Services;

namespace Casca.PrintAgent.Endpoints;

public static class OpenCashDrawerEndpoint
{
    public static IEndpointRouteBuilder MapOpenCashDrawer(this IEndpointRouteBuilder app)
    {
        app.MapPost("/printers/{name}/drawer",
            async (string name, IPrinterService printerService, CancellationToken ct) =>
            {
                var printerName = Uri.UnescapeDataString(name);
                try
                {
                    var success = await printerService.OpenCashDrawerAsync(printerName, ct);

                    return success
                        ? Results.Ok(new { message = $"Se envió la orden de abrir el cajón a '{printerName}'." })
                        : Results.NotFound(new { message = $"Impresora '{printerName}' no encontrada." });
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    return Results.Json(
                        new { message = $"No se pudo abrir el cajón con '{printerName}': {ex.Message}" },
                        statusCode: StatusCodes.Status502BadGateway);
                }
            })
            .WithName("OpenCashDrawer")
            .WithSummary("Abre el cajón de dinero conectado a la impresora indicada.");

        return app;
    }
}
