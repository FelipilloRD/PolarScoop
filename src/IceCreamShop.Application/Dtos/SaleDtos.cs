namespace IceCreamShop.Application.Dtos;

/// <summary>
/// Linea enviada para registrar una venta.
/// </summary>
public sealed record SaleLineRequest(int ProductId, int Quantity);

/// <summary>
/// Venta completa enviada por el cliente al servidor.
/// El servidor recalcula precios, impuestos y total: el cliente no manda dinero.
/// </summary>
public sealed record CreateSaleRequest(
    int EmployeeId,
    int? CustomerId,
    string PaymentMethod,
    decimal AmountReceived,
    string CardLast4,
    decimal ManualDiscountRate,
    List<SaleLineRequest> Lines);

/// <summary>
/// Linea de venta ya registrada.
/// </summary>
public sealed record SaleLineDto(int ProductId, string ProductName, int Quantity, decimal UnitPrice, decimal LineTotal);

/// <summary>
/// Venta registrada, lista para imprimir o listar.
/// </summary>
public sealed record SaleDto(
    int Id,
    string Number,
    DateTime SaleDate,
    string Status,
    string CustomerName,
    string EmployeeName,
    decimal Subtotal,
    decimal DiscountAmount,
    decimal Tax,
    decimal Total,
    string PaymentMethod,
    decimal AmountPaid,
    decimal Change,
    List<SaleLineDto> Lines);

/// <summary>
/// Resumen del dia para el tablero.
/// </summary>
public sealed record DashboardDto(
    decimal TodaySales,
    int TodayTickets,
    decimal AverageTicket,
    int ActiveProducts,
    int LowStockProducts,
    int LowStockFlavors,
    string TopFlavor);
