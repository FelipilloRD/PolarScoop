using IceCreamShop.Client;

namespace IceCreamShop.ConsoleClient.Ui;

/// <summary>
/// Utilidades de pantalla: titulos, tablas, entradas validadas y mensajes.
/// Todo el formato visual vive aqui para no repetirlo en cada menu.
/// </summary>
public static class ConsoleHelper
{
    private const int MenuWidth = 62;

    public static void Banner()
    {
        Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("==============================================================");
        Console.WriteLine("              POLARSCOOP - SALES CONTROL");
        Console.WriteLine("==============================================================");
        Console.ResetColor();
        Console.WriteLine("  Server  : " + Settings.ApiBaseUrl);
        Console.WriteLine("  Database: SQL Server LocalDB (IceCreamShopDb)");
        Console.WriteLine("==============================================================");
        Console.WriteLine();
    }

    public static void Header(string title)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(title.ToUpperInvariant());
        Console.WriteLine(new string('-', title.Length));
        Console.ResetColor();
    }

    public static void Menu(string title, params string[] options)
    {
        Menu(title, "Back", options);
    }

    public static void Menu(string title, string backLabel, params string[] options)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"[ {title} ]");
        Console.ResetColor();

        for (var index = 0; index < options.Length; index++)
        {
            Console.WriteLine($"  {index + 1}. {options[index]}");
        }

        Console.WriteLine($"  0. {backLabel}");
        Console.WriteLine(new string('-', MenuWidth));
    }

    public static string Prompt(string label)
    {
        Console.Write($"{label}: ");
        return Console.ReadLine()?.Trim() ?? string.Empty;
    }

    public static string RequiredPrompt(string label)
    {
        while (true)
        {
            var value = Prompt(label);
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            Error("This field is required.");
        }
    }

    public static int PromptInt(string label, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            var raw = Prompt(label);
            if (int.TryParse(raw, out var value) && value >= min && value <= max)
            {
                return value;
            }

            Error($"Enter a whole number between {min} and {max}.");
        }
    }

    public static decimal PromptDecimal(string label, decimal min = 0m)
    {
        while (true)
        {
            var raw = Prompt(label);
            if (decimal.TryParse(raw, out var value) && value >= min)
            {
                return value;
            }

            Error("Enter a valid amount.");
        }
    }

    public static DateTime PromptDate(string label)
    {
        while (true)
        {
            var raw = Prompt($"{label} (yyyy-MM-dd, Enter = today)");
            if (string.IsNullOrWhiteSpace(raw))
            {
                return DateTime.Today;
            }

            if (DateTime.TryParse(raw, out var value))
            {
                return value;
            }

            Error("Invalid date.");
        }
    }

    public static bool PromptYesNo(string label)
    {
        while (true)
        {
            var raw = Prompt($"{label} (Y/N)").ToLowerInvariant();
            if (raw is "y" or "yes" or "s" or "si" or "sÃ­")
            {
                return true;
            }

            if (raw is "n" or "no")
            {
                return false;
            }

            Error("Answer Y or N.");
        }
    }

    public static void Success(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"  OK: {message}");
        Console.ResetColor();
    }

    public static void Error(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"  ERROR: {message}");
        Console.ResetColor();
    }

    public static void Info(string message)
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine($"  {message}");
        Console.ResetColor();
    }

    public static void Table(string[] headers, IEnumerable<string[]> rows)
    {
        var data = rows.ToList();
        var widths = new int[headers.Length];

        for (var index = 0; index < headers.Length; index++)
        {
            widths[index] = headers[index].Length;
        }

        foreach (var row in data)
        {
            for (var index = 0; index < row.Length && index < widths.Length; index++)
            {
                widths[index] = Math.Max(widths[index], row[index]?.Length ?? 0);
            }
        }

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine(string.Join(" | ", headers.Select((header, index) => header.PadRight(widths[index]))));
        Console.WriteLine(new string('-', widths.Sum(width => width) + (headers.Length - 1) * 3));
        Console.ResetColor();

        foreach (var row in data)
        {
            Console.WriteLine(string.Join(" | ", row.Select((cell, index) => (cell ?? string.Empty).PadRight(widths[index]))));
        }

        if (data.Count == 0)
        {
            Info("No records found.");
        }

        Console.WriteLine();
    }

    public static void Pause()
    {
        Console.WriteLine();
        Console.Write("Press Enter to continue...");
        Console.ReadLine();
    }

    // Limpia la pantalla solo cuando hay consola real; con salida redirigida no se puede.
    private static void Clear()
    {
        if (Console.IsOutputRedirected)
        {
            return;
        }

        try
        {
            Console.Clear();
        }
        catch (IOException)
        {
            // Si la terminal no lo permite, se sigue sin limpiar.
        }
    }
}
