using IceCreamShop.Domain.Abstractions;
using IceCreamShop.Domain.Enums;
using IceCreamShop.Domain.Exceptions;

namespace IceCreamShop.Domain.Entities;

/// <summary>
/// Cliente de la heladeria. Hereda de Person e implementa el contrato de descuento.
/// </summary>
public class Customer : Person, IDiscountable
{
    // EF necesita el constructor vacio.
    protected Customer()
    {
    }

    // Sobrecarga 1: cliente regular con los datos minimos.
    public Customer(string firstName, string lastName, string code, string phone, string email)
        : base(firstName, lastName, code, phone, email)
    {
        CustomerType = CustomerType.Regular;
        LoyaltyPoints = 0;
    }

    // Sobrecarga 2: cliente con tipo de fidelidad definido.
    public Customer(
        string firstName,
        string lastName,
        string code,
        string phone,
        string email,
        CustomerType customerType,
        int loyaltyPoints)
        : this(firstName, lastName, code, phone, email)
    {
        CustomerType = customerType;
        LoyaltyPoints = Math.Max(0, loyaltyPoints);
    }

    public CustomerType CustomerType { get; private set; }

    public int LoyaltyPoints { get; private set; }

    public override string Role => "Customer";

    // Descuento por tipo de cliente, resuelto por polimorfismo.
    public decimal DiscountRate => CustomerType switch
    {
        CustomerType.Vip => 0.10m,
        CustomerType.Frequent => 0.05m,
        _ => 0m
    };

    // Acumula un punto por cada cien pesos consumidos.
    public void AccumulatePoints(decimal amount)
    {
        if (amount <= 0)
        {
            return;
        }

        LoyaltyPoints += (int)Math.Floor(amount / 100m);
    }

    public void UpgradeTo(CustomerType customerType)
    {
        if (customerType < CustomerType)
        {
            throw new BusinessRuleException("No se puede bajar el nivel de un cliente.");
        }

        CustomerType = customerType;
    }
}
