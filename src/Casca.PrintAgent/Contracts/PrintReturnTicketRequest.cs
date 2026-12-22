namespace Casca.PrintAgent.Contracts;

public record PrintReturnTicketRequest(
    string PrinterName,
    string StoreName,
    string? TenantName,
    string ReturnNumber,
    string SaleNumber,
    DateTime CreatedOnUtc,
    string? CustomerName,
    string? AttendedBy,
    string Reason,
    List<TicketItemRequest> Items,
    decimal Total,
    List<TicketPaymentRequest> Refunds,
    bool IsReprint = false,
    int PaperWidthMm = 80,
    bool IsDuplicate = false,
    bool OpenDrawer = false
);
