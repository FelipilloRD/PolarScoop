namespace IceCreamShop.Application.Dtos;

/// <summary>
/// Cliente con su nivel y descuento vigente.
/// </summary>
public sealed record CustomerDto(
    int Id,
    string FullName,
    string Code,
    string Phone,
    string Email,
    string CustomerType,
    int LoyaltyPoints,
    decimal DiscountRate);

/// <summary>
/// Alta de cliente. El codigo lo asigna el servidor y el tipo viaja como texto
/// para no acoplar los clientes al enum.
/// Solo se guardan los datos que la heladeria necesita para atender: nombre y contacto.
/// </summary>
public sealed record CreateCustomerRequest(
    string FirstName,
    string LastName,
    string Phone,
    string Email,
    string CustomerType);
