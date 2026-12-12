using IceCreamShop.Domain.Abstractions;
using IceCreamShop.Domain.Exceptions;

namespace IceCreamShop.Domain.Entities;

/// <summary>
/// Empleado que opera la caja. Hereda de Person y guarda sus credenciales.
/// </summary>
public class Employee : Person, IDiscountable
{
    // EF necesita el constructor vacio.
    protected Employee()
    {
    }

    // Sobrecarga 1: alta basica de cajero.
    public Employee(string firstName, string lastName, string code, string phone, string email, string username)
        : base(firstName, lastName, code, phone, email)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            throw new ValidationException("El usuario de acceso es obligatorio.");
        }

        Username = username.Trim().ToLowerInvariant();
        Position = Enums.EmployeePosition.Cashier;
        HiredAt = DateTime.Now;
    }

    // Sobrecarga 2: alta con puesto y turno.
    public Employee(
        string firstName,
        string lastName,
        string code,
        string phone,
        string email,
        string username,
        Enums.EmployeePosition position,
        string shift)
        : this(firstName, lastName, code, phone, email, username)
    {
        Position = position;
        Shift = string.IsNullOrWhiteSpace(shift) ? "Morning" : shift.Trim();
    }

    public string Username { get; private set; } = string.Empty;

    public string PasswordHash { get; private set; } = string.Empty;

    public Enums.EmployeePosition Position { get; private set; }

    public string Shift { get; private set; } = "Morning";

    public DateTime HiredAt { get; private set; }

    public override string Role => Position.ToString();

    // El empleado compra con descuento de personal.
    public decimal DiscountRate => 0.15m;

    // La entidad no sabe hashear, solo guarda el resultado que le entrega la capa de aplicacion.
    public void SetPasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new ValidationException("El hash de la contrasena no puede estar vacio.");
        }

        PasswordHash = passwordHash;
    }
}
