using IceCreamShop.Domain.Exceptions;

namespace IceCreamShop.Domain.Entities;

/// <summary>
/// Clase abstracta de toda persona del sistema.
/// Obliga a las hijas a declarar su rol y comparte aqui las validaciones.
/// </summary>
public abstract class Person : Common.Entity
{
    // Constructor vacio que exige Entity Framework.
    protected Person()
    {
    }

    // Constructor principal por el que pasa toda persona concreta.
    protected Person(string firstName, string lastName, string code, string phone, string email)
    {
        SetPersonalData(firstName, lastName, code, phone, email);
    }

    public string FirstName { get; protected set; } = string.Empty;

    public string LastName { get; protected set; } = string.Empty;

    // Codigo interno de la persona (cliente o empleado). No se piden datos sensibles.
    public string Code { get; protected set; } = string.Empty;

    public string Phone { get; protected set; } = string.Empty;

    public string Email { get; protected set; } = string.Empty;

    // Propiedad calculada, no se guarda en la base de datos.
    public string FullName => $"{FirstName} {LastName}".Trim();

    // Metodo abstracto: cada hija responde con su propio rol.
    public abstract string Role { get; }

    // Sobrecarga 1: actualiza solo el telefono.
    public void UpdateContact(string phone)
    {
        UpdateContact(phone, Email);
    }

    // Sobrecarga 2: actualiza telefono y correo.
    public void UpdateContact(string phone, string email)
    {
        if (string.IsNullOrWhiteSpace(phone))
        {
            throw new ValidationException("El telefono es obligatorio.");
        }

        Phone = phone.Trim();
        Email = email?.Trim().ToLowerInvariant() ?? string.Empty;
    }

    // Validacion compartida por todas las personas.
    protected void SetPersonalData(string firstName, string lastName, string code, string phone, string email)
    {
        if (string.IsNullOrWhiteSpace(firstName))
        {
            throw new ValidationException("El nombre es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(lastName))
        {
            throw new ValidationException("El apellido es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ValidationException("El codigo de la persona es obligatorio.");
        }

        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        Code = code.Trim();
        UpdateContact(phone, email);
    }
}
