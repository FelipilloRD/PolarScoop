namespace IceCreamShop.Domain.Entities;

/// <summary>
/// Pago con tarjeta: cobra una comision del dos por ciento al comercio.
/// </summary>
public class CardPayment : Payment
{
    // Comision que retiene el banco por cada transaccion.
    public const decimal FeeRate = 0.02m;

    // EF necesita el constructor vacio.
    protected CardPayment()
    {
    }

    // Sobrecarga 1: solo monto y ultimos cuatro digitos.
    public CardPayment(decimal amount, string last4) : base(amount)
    {
        Last4 = Normalize(last4);
    }

    // Sobrecarga 2: agrega el codigo de autorizacion del banco.
    public CardPayment(decimal amount, string last4, string authorizationCode) : this(amount, last4)
    {
        AuthorizationCode = string.IsNullOrWhiteSpace(authorizationCode) ? "N/A" : authorizationCode.Trim();
    }

    public string Last4 { get; private set; } = "0000";

    public string AuthorizationCode { get; private set; } = "N/A";

    public override string Method => "Card";

    public override decimal Fee => Math.Round(Amount * FeeRate, 2);

    private static string Normalize(string last4)
    {
        var digits = new string((last4 ?? string.Empty).Where(char.IsDigit).ToArray());

        return digits.Length >= 4 ? digits[^4..] : digits.PadLeft(4, '0');
    }
}
