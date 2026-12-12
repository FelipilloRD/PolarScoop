using System.Diagnostics;
using System.Net.Sockets;
using IceCreamShop.Client;

namespace IceCreamShop.Desktop;

/// <summary>
/// Levanta el servidor REST automaticamente si no esta corriendo.
/// Asi la app se abre con doble clic y no hay que iniciar la API a mano.
/// </summary>
public static class BackendLauncher
{
    public static Process? EnsureRunning()
    {
        if (IsPortOpen())
        {
            return null;
        }

        var dll = LocateApiDll();
        if (dll is null)
        {
            return null;
        }

        var start = new ProcessStartInfo("dotnet", $"\"{dll}\"")
        {
            WorkingDirectory = Path.GetDirectoryName(dll)!,
            CreateNoWindow = true,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };

        var process = Process.Start(start);
        if (process is null)
        {
            return null;
        }

        // Se leen los flujos para que el proceso no se bloquee por el buffer lleno.
        process.OutputDataReceived += (_, _) => { };
        process.ErrorDataReceived += (_, _) => { };
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        return WaitForPort(45) ? process : Kill(process);
    }

    private static Process? Kill(Process process)
    {
        try
        {
            process.Kill(entireProcessTree: true);
        }
        catch (InvalidOperationException)
        {
            // El proceso ya habia terminado.
        }

        return null;
    }

    // Busca la DLL compilada de la API subiendo desde la carpeta del ejecutable.
    private static string? LocateApiDll()
    {
        var root = FindRepositoryRoot();
        if (root is null)
        {
            return null;
        }

        var project = Path.Combine(root, "src", "IceCreamShop.Api");
        var candidates = new[]
        {
            Path.Combine(project, "bin", "Release", "net10.0", "IceCreamShop.Api.dll"),
            Path.Combine(project, "bin", "Debug", "net10.0", "IceCreamShop.Api.dll")
        };

        foreach (var candidate in candidates)
        {
            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        // Si nunca se compilo, se compila ahora en modo silencioso.
        BuildApi(Path.Combine(project, "IceCreamShop.Api.csproj"));

        return candidates.FirstOrDefault(File.Exists);
    }

    private static string? FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "IceCreamShop.slnx")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        return null;
    }

    private static void BuildApi(string projectFile)
    {
        if (!File.Exists(projectFile))
        {
            return;
        }

        try
        {
            var start = new ProcessStartInfo("dotnet", $"build \"{projectFile}\" -v q --nologo")
            {
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };

            using var process = Process.Start(start);
            process?.WaitForExit(180_000);
        }
        catch (InvalidOperationException)
        {
            // Si no se puede compilar, la app mostrara el error de conexion.
        }
    }

    private static bool IsPortOpen()
    {
        try
        {
            using var client = new TcpClient();
            var connect = client.ConnectAsync("127.0.0.1", Port).Wait(TimeSpan.FromMilliseconds(400));

            return connect && client.Connected;
        }
        catch (SocketException)
        {
            return false;
        }
    }

    private static bool WaitForPort(int seconds)
    {
        for (var attempt = 0; attempt < seconds; attempt++)
        {
            if (IsPortOpen())
            {
                return true;
            }

            Thread.Sleep(1000);
        }

        return false;
    }

    // Puerto que usa la API (coincide con appsettings y launchSettings).
    private static int Port => new Uri(Settings.ApiBaseUrl).Port;
}
