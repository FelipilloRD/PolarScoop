using IceCreamShop.Desktop;

// Punto de entrada moderno: top-level statements, sin static void Main.
// WinForms exige un hilo STA, asi que la app corre dentro de uno creado aqui.
var backend = BackendLauncher.EnsureRunning();

try
{
    var uiThread = new Thread(() =>
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new LoginForm());
    });

    uiThread.SetApartmentState(ApartmentState.STA);
    uiThread.Start();
    uiThread.Join();
}
finally
{
    // Si este proceso levanto la API, la apaga al cerrar la ventana.
    backend?.Dispose();
}
