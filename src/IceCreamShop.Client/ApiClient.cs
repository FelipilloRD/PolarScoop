using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using IceCreamShop.Application.Dtos;

namespace IceCreamShop.Client;

/// <summary>
/// Cliente HTTP del servidor. Es el unico punto que conoce la URL de la API.
/// Lo usa la aplicacion de escritorio.
/// </summary>
public sealed class ApiClient
{
    private readonly HttpClient _http;

    private readonly JsonSerializerOptions _json = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    public ApiClient(string baseUrl)
    {
        _http = new HttpClient { BaseAddress = new Uri(baseUrl), Timeout = TimeSpan.FromSeconds(20) };
    }

    public string? Token { get; private set; }

    public async Task<LoginResponse> LoginAsync(string username, string password)
    {
        var response = await PostAsync<LoginResponse>("api/auth/login", new LoginRequest(username, password));

        // A partir de aqui toda peticion viaja con el token de sesion.
        Token = response.Token;
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", response.Token);

        return response;
    }

    public Task<DashboardDto> GetDashboardAsync()
    {
        return GetAsync<DashboardDto>("api/reports/dashboard");
    }

    public Task<List<FlavorDto>> GetFlavorsAsync(bool onlyAvailable = false)
    {
        return GetAsync<List<FlavorDto>>($"api/flavors?onlyAvailable={onlyAvailable.ToString().ToLower()}");
    }

    public Task<FlavorDto> CreateFlavorAsync(CreateFlavorRequest request)
    {
        return PostAsync<FlavorDto>("api/flavors", request);
    }

    public Task<FlavorDto> RestockFlavorAsync(int id, int scoops)
    {
        return PostAsync<FlavorDto>($"api/flavors/{id}/restock", new RestockFlavorRequest(scoops));
    }

    public Task<FlavorDto> SetFlavorAvailabilityAsync(int id, bool available)
    {
        return PatchAsync<FlavorDto>($"api/flavors/{id}/availability?available={available.ToString().ToLower()}");
    }

    public Task<List<ProductDto>> SearchProductsAsync(string? term = null, string? kind = null)
    {
        var query = "api/products?take=100";

        if (!string.IsNullOrWhiteSpace(term))
        {
            query += $"&term={Uri.EscapeDataString(term)}";
        }

        if (!string.IsNullOrWhiteSpace(kind))
        {
            query += $"&kind={Uri.EscapeDataString(kind)}";
        }

        return GetAsync<List<ProductDto>>(query);
    }

    public Task<ProductDto> CreateIceCreamAsync(CreateIceCreamRequest request)
    {
        return PostAsync<ProductDto>("api/products/icecreams", request);
    }

    public Task<ProductDto> CreateBeverageAsync(CreateBeverageRequest request)
    {
        return PostAsync<ProductDto>("api/products/beverages", request);
    }

    public Task<ProductDto> RestockProductAsync(int id, int quantity)
    {
        return PostAsync<ProductDto>($"api/products/{id}/restock", new RestockProductRequest(quantity));
    }

    public Task<ProductDto> UpdatePriceAsync(int id, decimal basePrice)
    {
        return PutAsync<ProductDto>($"api/products/{id}/price", new UpdatePriceRequest(basePrice));
    }

    public Task<ProductDto> SetProductActiveAsync(int id, bool active)
    {
        return PatchAsync<ProductDto>($"api/products/{id}/active?active={active.ToString().ToLower()}");
    }

    public Task<ProductDto> DeleteProductAsync(int id)
    {
        return DeleteAsync<ProductDto>($"api/products/{id}");
    }

    public Task<List<CustomerDto>> GetCustomersAsync(string? term = null)
    {
        var query = string.IsNullOrWhiteSpace(term) ? "api/customers" : $"api/customers?term={Uri.EscapeDataString(term)}";

        return GetAsync<List<CustomerDto>>(query);
    }

    public Task<CustomerDto> CreateCustomerAsync(CreateCustomerRequest request)
    {
        return PostAsync<CustomerDto>("api/customers", request);
    }

    public Task<CustomerDto> UpgradeCustomerAsync(int id, string level)
    {
        return PatchAsync<CustomerDto>($"api/customers/{id}/level?level={Uri.EscapeDataString(level)}");
    }

    public Task<SaleDto> CreateSaleAsync(CreateSaleRequest request)
    {
        return PostAsync<SaleDto>("api/sales", request);
    }

    public Task<List<SaleDto>> GetSalesAsync(DateTime date)
    {
        return GetAsync<List<SaleDto>>($"api/sales?date={date:yyyy-MM-dd}");
    }

    private async Task<T> GetAsync<T>(string url)
    {
        GuardToken();

        var response = await _http.GetAsync(url);
        return await ReadAsync<T>(response);
    }

    private async Task<T> PostAsync<T>(string url, object body)
    {
        var response = await _http.PostAsJsonAsync(url, body);
        return await ReadAsync<T>(response);
    }

    private async Task<T> PutAsync<T>(string url, object body)
    {
        GuardToken();

        var response = await _http.PutAsJsonAsync(url, body);
        return await ReadAsync<T>(response);
    }

    private async Task<T> PatchAsync<T>(string url)
    {
        GuardToken();

        var request = new HttpRequestMessage(HttpMethod.Patch, url);
        var response = await _http.SendAsync(request);

        return await ReadAsync<T>(response);
    }

    private async Task<T> DeleteAsync<T>(string url)
    {
        GuardToken();

        var request = new HttpRequestMessage(HttpMethod.Delete, url);
        var response = await _http.SendAsync(request);

        return await ReadAsync<T>(response);
    }

    // Lee la respuesta y traduce el error del servidor al mensaje que ve el cajero.
    private async Task<T> ReadAsync<T>(HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync();
            throw new ApiException(ExtractError(body, (int)response.StatusCode));
        }

        var result = await response.Content.ReadFromJsonAsync<T>(_json);

        return result ?? throw new ApiException("El servidor respondio vacio.");
    }

    private static string ExtractError(string body, int statusCode)
    {
        try
        {
            using var document = JsonDocument.Parse(body);
            if (document.RootElement.TryGetProperty("error", out var error))
            {
                return error.GetString() ?? $"Error {statusCode}.";
            }
        }
        catch (JsonException)
        {
            // Si no es JSON, se muestra el codigo HTTP.
        }

        return $"Error {statusCode} del servidor.";
    }

    private void GuardToken()
    {
        if (string.IsNullOrWhiteSpace(Token))
        {
            throw new ApiException("No hay sesion activa.");
        }
    }
}
