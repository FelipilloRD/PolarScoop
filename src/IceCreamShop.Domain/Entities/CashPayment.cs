using IceCreamShop.Domain.Exceptions;

namespace IceCreamShop.Domain.Entities;

/// <summary>
/// Pago en efectivo: guarda lo recibido y calcula el cambio.
/// </summary>
public class CashPayment : Payment
{
    // EF necesita el constructor vacio.
    protected CashPayment()
    {
    }

    public CashPayment(decimal amount, decimal receivedAmount) : base(amount)
    {
        if (receivedAmount < amount)
        {
            throw new BusinessRuleException("El efectivo recibido no cubre el total.");
        }

        ReceivedAmount = Math.Round(receivedAmount, 2);
    }

    public decimal ReceivedAmount { get; private set; }

    public decimal Change => Math.Round(ReceivedAmount - Amount, 2);

    public override string Method => "Cash";

    // El efectivo no genera comision.
    public override decimal Fee => 0m;
}
