using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using Casca.PrintAgent.Contracts;

namespace Casca.PrintAgent.Services;

public static class ReturnTicketRenderer
{
    private const float Margin = 10f;

    public static void Render(Graphics graphics, PrintReturnTicketRequest ticket, float paperWidth)
    {
        graphics.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit;
        graphics.SmoothingMode = SmoothingMode.None;
        graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
        graphics.PixelOffsetMode = PixelOffsetMode.None;

        using var canvas = new SaleTicketRenderer.TicketCanvas(graphics, paperWidth - Margin * 2);

        canvas.Logo();
        canvas.Gap(6f);

        if (!string.IsNullOrWhiteSpace(ticket.TenantName))
            canvas.WrappedCentered(ticket.TenantName, canvas.Tenant);

        canvas.Centered(ticket.StoreName, canvas.Title);
        canvas.Separator();

        canvas.Centered("*** DEVOLUCIÓN ***", canvas.Bold);
        if (ticket.IsReprint)
            canvas.Centered("*** REIMPRESIÓN ***", canvas.Bold);
        if (ticket.IsDuplicate)
            canvas.Centered("*** DUPLICADO ***", canvas.Bold);
        canvas.Gap(2f);

        canvas.Row("Folio:", ticket.ReturnNumber, canvas.Normal);
        canvas.Row("Venta:", ticket.SaleNumber, canvas.Normal);
        canvas.Row("Fecha:", Date(ticket.CreatedOnUtc.ToLocalTime()), canvas.Normal);
        if (ticket.IsReprint)
            canvas.Row("Reimpreso:", Date(DateTime.Now), canvas.Normal);

        if (!string.IsNullOrWhiteSpace(ticket.CustomerName))
            canvas.Row("Cliente:", ticket.CustomerName, canvas.Normal);

        canvas.Separator();

        foreach (var item in ticket.Items)
        {
            canvas.Wrapped(item.ProductName, canvas.Normal);
            canvas.Row(
                $"{item.Quantity.ToString("0.##", CultureInfo.InvariantCulture)} x {SaleTicketRenderer.Money(item.UnitPrice)}",
                SaleTicketRenderer.Money(item.Total),
                canvas.Normal);
            canvas.Gap(2f);
        }

        canvas.Separator();
        canvas.Row("TOTAL DEVUELTO:", SaleTicketRenderer.Money(ticket.Total), canvas.Bold);

        canvas.Separator();
        canvas.Wrapped("Reembolso", canvas.Bold);
        canvas.Gap(2f);
        foreach (var refund in ticket.Refunds)
            canvas.Row($"{refund.MethodLabel}:", SaleTicketRenderer.Money(refund.Amount), canvas.Normal);

        canvas.Separator();
        canvas.Wrapped("Motivo", canvas.Bold);
        canvas.Wrapped(ticket.Reason, canvas.Small);

        canvas.Separator();
        canvas.Gap(24f);
        canvas.Centered("______________________________", canvas.Small);
        canvas.Centered("Firma del cliente", canvas.Small);
        canvas.Gap(4f);

        if (!string.IsNullOrWhiteSpace(ticket.AttendedBy))
            canvas.WrappedCentered($"Atendió: {ticket.AttendedBy}", canvas.Small);

        canvas.Gap(30f);
    }

    private static string Date(DateTime value) =>
        value.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
}
