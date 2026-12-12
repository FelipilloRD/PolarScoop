namespace IceCreamShop.Client;

/// <summary>
/// Configuracion del cliente: la URL del servidor se puede cambiar por variable de entorno
/// sin recompilar, util cuando la API corre en otra maquina.
/// </summary>
public static class Settings
{
    public const string DefaultApiUrl = "http://localhost:5199";

    public static string ApiBaseUrl =>
        Environment.GetEnvironmentVariable("ICE_CREAM_API_URL") ?? DefaultApiUrl;
}
