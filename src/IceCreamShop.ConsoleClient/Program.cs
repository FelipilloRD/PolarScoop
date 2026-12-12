using IceCreamShop.ConsoleClient.Ui;

// Punto de entrada moderno: top-level statements, sin static void Main.
// El programa corre en bucle hasta que el usuario decide salir.
var app = new ShopConsoleApp();

await app.RunAsync();
