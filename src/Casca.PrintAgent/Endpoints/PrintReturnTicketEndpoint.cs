using Casca.PrintAgent.Contracts;
using Casca.PrintAgent.Services;

namespace Casca.PrintAgent.Endpoints;

public static class PrintReturnTicketEndpoint
{
    public static IEndpointRouteBuilder MapPrintReturnTicket(this IEndpointRouteBuilder app)
    {
        app.MapPost("/tickets/return",
            async (PrintReturnTicketRequest request, IPrinterService printerService, CancellationToken ct) =>
            {
                if (string.IsNullOrWhiteSpace(request.PrinterName))
                    return Results.BadRequest(new { message = "El nombre de la impresora es requerido." });

                if (request.Items is null || request.Items.Count == 0)
                    return Results.BadRequest(new { message = "El ticket debe contener al menos una partida." });

                try
                {
                    var success = await printerService.PrintReturnTicketAsync(request, ct);

                    return success
                        ? Results.Ok(new { message = $"Ticket '{request.ReturnNumber}' enviado a '{request.PrinterName}'." })
                        : Results.NotFound(new { message = $"Impresora '{request.PrinterName}' no encontrada." });
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    return Results.Json(
                        new { message = $"No se pudo imprimir en '{request.PrinterName}': {ex.Message}" },
                        statusCode: StatusCodes.Status502BadGateway);
                }
            })
            .WithName("PrintReturnTicket")
            .WithSummary("Imprime el ticket de una devolución en la impresora indicada.");

        return app;
    }
}
