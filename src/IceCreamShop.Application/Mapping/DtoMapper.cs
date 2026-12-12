using IceCreamShop.Application.Dtos;
using IceCreamShop.Domain.Entities;
using IceCreamShop.Domain.Enums;

namespace IceCreamShop.Application.Mapping;

/// <summary>
/// Conversion de entidades a DTO. Un solo lugar para que la API y la aplicacion
/// muestren exactamente los mismos datos.
/// </summary>
public static class DtoMapper
{
    public static FlavorDto ToDto(this Flavor flavor)
    {
        return new FlavorDto(
            flavor.Id,
            flavor.Name,
            flavor.Category.ToString(),
            flavor.ExtraCost,
            flavor.StockInScoops,
            flavor.IsAvailable);
    }

    public static ProductDto ToDto(this Product product)
    {
        var detail = product switch
        {
            IceCreamProduct iceCream =>
                $"{iceCream.Scoops} bolas | {iceCream.Presentation} | {iceCream.Flavor?.Name ?? "Sin sabor"}",
            Beverage beverage => $"{beverage.Brand} | {beverage.VolumeMl} ml",
            _ => product.ProductKind
        };

        var flavorId = product is IceCreamProduct iceCreamProduct ? iceCreamProduct.FlavorId : 0;
        var scoops = product is IceCreamProduct scoped ? scoped.Scoops : 0;
        var presentation = product is IceCreamProduct served ? served.Presentation.ToString() : "-";

        return new ProductDto(
            product.Id,
            product.Code,
            product.Name,
            product.ProductKind,
            detail,
            product.BasePrice,
            product.UnitPrice,
            product.Stock,
            product.IsActive,
            flavorId,
            scoops,
            presentation);
    }

    public static CustomerDto ToDto(this Customer customer)
    {
        return new CustomerDto(
            customer.Id,
            customer.FullName,
            customer.Code,
            customer.Phone,
            customer.Email,
            customer.CustomerType.ToString(),
            customer.LoyaltyPoints,
            customer.DiscountRate);
    }

    public static SaleLineDto ToDto(this SaleItem item)
    {
        return new SaleLineDto(item.ProductId, item.ProductName, item.Quantity, item.UnitPrice, item.LineTotal);
    }

    public static SaleDto ToDto(this Sale sale)
    {
        // El cambio solo existe en pagos en efectivo; con tarjeta queda en cero.
        var change = sale.Payment is CashPayment cash ? cash.Change : 0m;
        var method = PaymentName(sale.Payment);

        // En efectivo se informa lo que entrego el cliente; en tarjeta, el monto cobrado.
        var paid = sale.Payment is CashPayment cashPayment
            ? cashPayment.ReceivedAmount
            : sale.Payment?.Amount ?? 0m;

        return new SaleDto(
            sale.Id,
            sale.Number,
            sale.SaleDate,
            StatusName(sale.Status),
            sale.Customer?.FullName ?? "Cliente de paso",
            sale.Employee?.FullName ?? "Sin empleado",
            sale.Subtotal,
            sale.DiscountAmount,
            sale.Tax,
            sale.Total,
            method,
            paid,
            change,
            sale.Items.Select(item => item.ToDto()).ToList());
    }

    // El medio de pago se guarda en ingles; la ventana lo muestra en espanol.
    private static string PaymentName(Payment? payment)
    {
        return payment?.Method switch
        {
            "Cash" => "Efectivo",
            "Card" => "Tarjeta",
            null => "Pendiente",
            var other => other
        };
    }

    private static string StatusName(SaleStatus status)
    {
        return status switch
        {
            SaleStatus.Paid => "Pagada",
            SaleStatus.Cancelled => "Anulada",
            _ => "Abierta"
        };
    }

    public static CustomerType ParseCustomerType(string? value)
    {
        return Enum.TryParse<CustomerType>(value, true, out var parsed) ? parsed : CustomerType.Regular;
    }

    public static Presentation ParsePresentation(string? value)
    {
        return Enum.TryParse<Presentation>(value, true, out var parsed) ? parsed : Presentation.Cup;
    }

    public static FlavorCategory ParseFlavorCategory(string? value)
    {
        return Enum.TryParse<FlavorCategory>(value, true, out var parsed) ? parsed : FlavorCategory.Cream;
    }
}
