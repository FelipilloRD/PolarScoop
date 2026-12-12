using IceCreamShop.Application.Dtos;
using IceCreamShop.Client;

namespace IceCreamShop.ConsoleClient.Ui;

/// <summary>
/// Toda la interaccion con el cajero: login, menus y flujos de cada modulo.
/// El programa se mantiene en bucle hasta que el usuario decide salir.
/// </summary>
public sealed class ShopConsoleApp
{
    private readonly ApiClient _api = new(Settings.ApiBaseUrl);

    private LoginResponse? _session;

    public async Task RunAsync()
    {
        ConsoleHelper.Banner();
        Console.WriteLine("Connecting to the server...");

        while (!await TryLoginAsync())
        {
            if (!ConsoleHelper.PromptYesNo("Do you want to try again?"))
            {
                SayGoodbye();
                return;
            }
        }

        // Bucle principal: solo sale cuando el cajero confirma que no quiere seguir.
        while (true)
        {
            var option = ShowMainMenu();

            switch (option)
            {
                case 1:
                    await SafeAsync(ShowDashboardAsync);
                    break;
                case 2:
                    await FlavorsMenuAsync();
                    break;
                case 3:
                    await ProductsMenuAsync();
                    break;
                case 4:
                    await SafeAsync(NewSaleAsync);
                    break;
                case 5:
                    await SafeAsync(SalesHistoryAsync);
                    break;
                case 6:
                    await CustomersMenuAsync();
                    break;
                case 0:
                    if (!ConsoleHelper.PromptYesNo("Do you want to use the program again?"))
                    {
                        SayGoodbye();
                        return;
                    }

                    break;
                default:
                    ConsoleHelper.Error("Invalid option.");
                    break;
            }
        }
    }

    private async Task<bool> TryLoginAsync()
    {
        ConsoleHelper.Header("Employee login");

        var username = ConsoleHelper.RequiredPrompt("Username (admin / cajero)");
        var password = ConsoleHelper.RequiredPrompt("Password");

        try
        {
            _session = await _api.LoginAsync(username, password);
            ConsoleHelper.Success($"Welcome, {_session.FullName} ({_session.Role}).");

            return true;
        }
        catch (ApiException exception)
        {
            ConsoleHelper.Error(exception.Message);
        }
        catch (HttpRequestException)
        {
            ConsoleHelper.Error($"Cannot reach the API at {Settings.ApiBaseUrl}. Start IceCreamShop.Api first.");
        }

        return false;
    }

    private int ShowMainMenu()
    {
        ConsoleHelper.Banner();
        ConsoleHelper.Info($"User: {_session?.FullName} | Role: {_session?.Role}");
        ConsoleHelper.Menu(
            "Main menu",
            "Exit",
            "Dashboard",
            "Flavors",
            "Products",
            "New sale",
            "Sales history",
            "Customers");

        return ConsoleHelper.PromptInt("Option", 0, 6);
    }

    private async Task ShowDashboardAsync()
    {
        var dashboard = await _api.GetDashboardAsync();

        ConsoleHelper.Header("Dashboard - today");
        Console.WriteLine($"  Sales total     : RD$ {dashboard.TodaySales:N2}");
        Console.WriteLine($"  Tickets         : {dashboard.TodayTickets}");
        Console.WriteLine($"  Average ticket  : RD$ {dashboard.AverageTicket:N2}");
        Console.WriteLine($"  Active products : {dashboard.ActiveProducts}");
        Console.WriteLine($"  Low stock items : {dashboard.LowStockProducts} products / {dashboard.LowStockFlavors} flavors");
        Console.WriteLine($"  Top product     : {dashboard.TopFlavor}");
        ConsoleHelper.Pause();
    }

    private async Task FlavorsMenuAsync()
    {
        while (true)
        {
            ConsoleHelper.Banner();
            ConsoleHelper.Menu("Flavors", "List all flavors", "List available flavors", "Add flavor", "Restock flavor", "Enable / disable flavor");

            switch (ConsoleHelper.PromptInt("Option", 0, 5))
            {
                case 1:
                    await SafeAsync(() => ListFlavorsAsync(false));
                    break;
                case 2:
                    await SafeAsync(() => ListFlavorsAsync(true));
                    break;
                case 3:
                    await SafeAsync(CreateFlavorAsync);
                    break;
                case 4:
                    await SafeAsync(RestockFlavorAsync);
                    break;
                case 5:
                    await SafeAsync(ToggleFlavorAsync);
                    break;
                case 0:
                    return;
            }
        }
    }

    private async Task ListFlavorsAsync(bool onlyAvailable)
    {
        var flavors = await _api.GetFlavorsAsync(onlyAvailable);

        ConsoleHelper.Header(onlyAvailable ? "Available flavors" : "All flavors");
        ConsoleHelper.Table(
            new[] { "ID", "Name", "Category", "Extra", "Scoops", "State" },
            flavors.Select(flavor => new[]
            {
                flavor.Id.ToString(),
                flavor.Name,
                flavor.Category,
                $"RD$ {flavor.ExtraCost:N2}",
                flavor.StockInScoops.ToString(),
                flavor.IsAvailable ? "Available" : "Out"
            }));

        ConsoleHelper.Pause();
    }

    private async Task CreateFlavorAsync()
    {
        ConsoleHelper.Header("Add flavor");

        var name = ConsoleHelper.RequiredPrompt("Name");
        var category = ConsoleHelper.RequiredPrompt("Category (Cream / Fruit / Special)");
        var scoops = ConsoleHelper.PromptInt("Scoops in stock", 0, 10000);
        var extraCost = ConsoleHelper.PromptDecimal("Extra cost per scoop");

        await _api.CreateFlavorAsync(new CreateFlavorRequest(name, category, scoops, extraCost));
        ConsoleHelper.Success($"Flavor '{name}' created.");
        ConsoleHelper.Pause();
    }

    private async Task RestockFlavorAsync()
    {
        ConsoleHelper.Header("Restock flavor");

        var id = ConsoleHelper.PromptInt("Flavor ID", 1);
        var scoops = ConsoleHelper.PromptInt("Scoops to add", 1, 10000);

        var flavor = await _api.RestockFlavorAsync(id, scoops);
        ConsoleHelper.Success($"{flavor.Name} now has {flavor.StockInScoops} scoops.");
        ConsoleHelper.Pause();
    }

    private async Task ToggleFlavorAsync()
    {
        ConsoleHelper.Header("Enable / disable flavor");

        var id = ConsoleHelper.PromptInt("Flavor ID", 1);
        var available = ConsoleHelper.PromptYesNo("Make it available?");

        var flavor = await _api.SetFlavorAvailabilityAsync(id, available);
        ConsoleHelper.Success($"{flavor.Name} is now {(flavor.IsAvailable ? "available" : "out of stock")}.");
        ConsoleHelper.Pause();
    }

    private async Task ProductsMenuAsync()
    {
        while (true)
        {
            ConsoleHelper.Banner();
            ConsoleHelper.Menu(
                "Products",
                "List all products",
                "Search product",
                "Add ice cream",
                "Add beverage",
                "Restock product",
                "Change price",
                "Enable / disable product");

            switch (ConsoleHelper.PromptInt("Option", 0, 7))
            {
                case 1:
                    await SafeAsync(() => ListProductsAsync(null));
                    break;
                case 2:
                    await SafeAsync(SearchProductAsync);
                    break;
                case 3:
                    await SafeAsync(CreateIceCreamAsync);
                    break;
                case 4:
                    await SafeAsync(CreateBeverageAsync);
                    break;
                case 5:
                    await SafeAsync(RestockProductAsync);
                    break;
                case 6:
                    await SafeAsync(ChangePriceAsync);
                    break;
                case 7:
                    await SafeAsync(ToggleProductAsync);
                    break;
                case 0:
                    return;
            }
        }
    }

    private async Task ListProductsAsync(string? term)
    {
        var products = await _api.SearchProductsAsync(term);

        ConsoleHelper.Header(term is null ? "Catalog" : $"Results for '{term}'");
        ConsoleHelper.Table(
            new[] { "ID", "Code", "Name", "Type", "Detail", "Price", "Stock", "State" },
            products.Select(product => new[]
            {
                product.Id.ToString(),
                product.Code,
                product.Name,
                product.Kind,
                product.Detail,
                $"RD$ {product.UnitPrice:N2}",
                product.Stock.ToString(),
                product.IsActive ? "Active" : "Inactive"
            }));

        ConsoleHelper.Pause();
    }

    private async Task SearchProductAsync()
    {
        ConsoleHelper.Header("Search product");

        var term = ConsoleHelper.RequiredPrompt("Name or code");
        await ListProductsAsync(term);
    }

    private async Task CreateIceCreamAsync()
    {
        ConsoleHelper.Header("Add ice cream");

        var code = ConsoleHelper.RequiredPrompt("Code (example HEL-010)");
        var name = ConsoleHelper.RequiredPrompt("Name");
        var basePrice = ConsoleHelper.PromptDecimal("Base price");
        var stock = ConsoleHelper.PromptInt("Stock", 0, 10000);
        var scoops = ConsoleHelper.PromptInt("Scoops per unit", 1, 4);
        var presentation = ConsoleHelper.RequiredPrompt("Presentation (Cup / Cone / Waffle)");
        var flavorId = ConsoleHelper.PromptInt("Flavor ID", 1);

        var product = await _api.CreateIceCreamAsync(
            new CreateIceCreamRequest(code, name, basePrice, stock, scoops, presentation, flavorId));

        ConsoleHelper.Success($"'{product.Name}' created at RD$ {product.UnitPrice:N2}.");
        ConsoleHelper.Pause();
    }

    private async Task CreateBeverageAsync()
    {
        ConsoleHelper.Header("Add beverage");

        var code = ConsoleHelper.RequiredPrompt("Code (example BEB-010)");
        var name = ConsoleHelper.RequiredPrompt("Name");
        var basePrice = ConsoleHelper.PromptDecimal("Price");
        var stock = ConsoleHelper.PromptInt("Stock", 0, 10000);
        var brand = ConsoleHelper.RequiredPrompt("Brand");
        var volume = ConsoleHelper.PromptInt("Volume in ml", 100, 3000);

        var product = await _api.CreateBeverageAsync(new CreateBeverageRequest(code, name, basePrice, stock, brand, volume));

        ConsoleHelper.Success($"'{product.Name}' created at RD$ {product.UnitPrice:N2}.");
        ConsoleHelper.Pause();
    }

    private async Task RestockProductAsync()
    {
        ConsoleHelper.Header("Restock product");

        var id = ConsoleHelper.PromptInt("Product ID", 1);
        var quantity = ConsoleHelper.PromptInt("Units to add", 1, 10000);

        var product = await _api.RestockProductAsync(id, quantity);
        ConsoleHelper.Success($"{product.Name} now has {product.Stock} units.");
        ConsoleHelper.Pause();
    }

    private async Task ChangePriceAsync()
    {
        ConsoleHelper.Header("Change price");

        var id = ConsoleHelper.PromptInt("Product ID", 1);
        var price = ConsoleHelper.PromptDecimal("New base price");

        var product = await _api.UpdatePriceAsync(id, price);
        ConsoleHelper.Success($"{product.Name} now sells at RD$ {product.UnitPrice:N2}.");
        ConsoleHelper.Pause();
    }

    private async Task ToggleProductAsync()
    {
        ConsoleHelper.Header("Enable / disable product");

        var id = ConsoleHelper.PromptInt("Product ID", 1);
        var active = ConsoleHelper.PromptYesNo("Activate it?");

        var product = await _api.SetProductActiveAsync(id, active);
        ConsoleHelper.Success($"{product.Name} is now {(product.IsActive ? "active" : "inactive")}.");
        ConsoleHelper.Pause();
    }

    private async Task CustomersMenuAsync()
    {
        while (true)
        {
            ConsoleHelper.Banner();
            ConsoleHelper.Menu("Customers", "List customers", "Search customer", "Add customer", "Change level");

            switch (ConsoleHelper.PromptInt("Option", 0, 4))
            {
                case 1:
                    await SafeAsync(() => ListCustomersAsync(null));
                    break;
                case 2:
                    await SafeAsync(SearchCustomerAsync);
                    break;
                case 3:
                    await SafeAsync(CreateCustomerAsync);
                    break;
                case 4:
                    await SafeAsync(UpgradeCustomerAsync);
                    break;
                case 0:
                    return;
            }
        }
    }

    private async Task ListCustomersAsync(string? term)
    {
        var customers = await _api.GetCustomersAsync(term);

        ConsoleHelper.Header(term is null ? "Customers" : $"Results for '{term}'");
        ConsoleHelper.Table(
            new[] { "ID", "Name", "Code", "Phone", "Level", "Points", "Discount" },
            customers.Select(customer => new[]
            {
                customer.Id.ToString(),
                customer.FullName,
                customer.Code,
                customer.Phone,
                customer.CustomerType,
                customer.LoyaltyPoints.ToString(),
                $"{customer.DiscountRate:P0}"
            }));

        ConsoleHelper.Pause();
    }

    private async Task SearchCustomerAsync()
    {
        ConsoleHelper.Header("Search customer");

        var term = ConsoleHelper.RequiredPrompt("Name, code or phone");
        await ListCustomersAsync(term);
    }

    private async Task CreateCustomerAsync()
    {
        ConsoleHelper.Header("Add customer");

        var firstName = ConsoleHelper.RequiredPrompt("First name");
        var lastName = ConsoleHelper.RequiredPrompt("Last name");
        var phone = ConsoleHelper.RequiredPrompt("Phone");
        var email = ConsoleHelper.Prompt("Email (optional)");
        var level = ConsoleHelper.RequiredPrompt("Level (Regular / Frequent / Vip)");

        var customer = await _api.CreateCustomerAsync(
            new CreateCustomerRequest(firstName, lastName, phone, email, level));

        ConsoleHelper.Success($"Customer '{customer.FullName}' created as {customer.Code} with {customer.DiscountRate:P0} discount.");
        ConsoleHelper.Pause();
    }

    private async Task UpgradeCustomerAsync()
    {
        ConsoleHelper.Header("Change customer level");

        var id = ConsoleHelper.PromptInt("Customer ID", 1);
        var level = ConsoleHelper.RequiredPrompt("New level (Frequent / Vip)");

        var customer = await _api.UpgradeCustomerAsync(id, level);
        ConsoleHelper.Success($"{customer.FullName} is now {customer.CustomerType}.");
        ConsoleHelper.Pause();
    }

    private async Task NewSaleAsync()
    {
        ConsoleHelper.Banner();
        ConsoleHelper.Header("New sale");

        var customers = await _api.GetCustomersAsync();
        ConsoleHelper.Table(
            new[] { "ID", "Name", "Level", "Discount" },
            customers.Select(customer => new[]
            {
                customer.Id.ToString(),
                customer.FullName,
                customer.CustomerType,
                $"{customer.DiscountRate:P0}"
            }));

        var customerId = ConsoleHelper.PromptInt("Customer ID (0 = walk-in)", 0);
        var lines = new List<SaleLineRequest>();
        var preview = new List<string[]>();
        decimal runningTotal = 0m;

        // Se agregan productos hasta que el cajero deja el codigo vacio.
        while (true)
        {
            var code = ConsoleHelper.Prompt("Product code (Enter to finish)");
            if (string.IsNullOrWhiteSpace(code))
            {
                break;
            }

            var found = await _api.SearchProductsAsync(code);
            var product = found.FirstOrDefault(item => item.Code.Equals(code, StringComparison.OrdinalIgnoreCase));

            if (product is null)
            {
                ConsoleHelper.Error($"No product with code '{code}'.");
                continue;
            }

            var quantity = ConsoleHelper.PromptInt($"Quantity of {product.Name}", 1, product.Stock);
            var lineTotal = product.UnitPrice * quantity;
            runningTotal += lineTotal;

            lines.Add(new SaleLineRequest(product.Id, quantity));
            preview.Add(new[] { product.Code, product.Name, quantity.ToString(), $"RD$ {product.UnitPrice:N2}", $"RD$ {lineTotal:N2}" });

            ConsoleHelper.Table(new[] { "Code", "Product", "Qty", "Price", "Total" }, preview);
            ConsoleHelper.Info($"Running total: RD$ {runningTotal:N2}");
        }

        if (lines.Count == 0)
        {
            ConsoleHelper.Error("The sale has no items.");
            ConsoleHelper.Pause();
            return;
        }

        ConsoleHelper.Header("Payment");
        var method = ConsoleHelper.RequiredPrompt("Payment method (Cash / Card)");
        var isCash = method.Equals("Cash", StringComparison.OrdinalIgnoreCase);
        var received = isCash ? ConsoleHelper.PromptDecimal("Cash received") : 0m;
        var cardLast4 = isCash ? string.Empty : ConsoleHelper.RequiredPrompt("Card last 4 digits");

        var sale = await _api.CreateSaleAsync(
            new CreateSaleRequest(_session?.EmployeeId ?? 0, customerId == 0 ? null : customerId, method, received, cardLast4, 0m, lines));

        PrintReceipt(sale);
        ConsoleHelper.Pause();
    }

    private void PrintReceipt(SaleDto sale)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("==============================================================");
        Console.WriteLine("                   POLARSCOOP - RECEIPT");
        Console.WriteLine("==============================================================");
        Console.ResetColor();
        Console.WriteLine($"  Ticket     : {sale.Number}");
        Console.WriteLine($"  Date       : {sale.SaleDate:yyyy-MM-dd HH:mm}");
        Console.WriteLine($"  Cashier    : {sale.EmployeeName}");
        Console.WriteLine($"  Customer   : {sale.CustomerName}");
        Console.WriteLine(new string('-', 62));

        foreach (var line in sale.Lines)
        {
            Console.WriteLine($"  {line.Quantity,3} x {line.ProductName,-28} RD$ {line.LineTotal,9:N2}");
        }

        Console.WriteLine(new string('-', 62));
        Console.WriteLine($"  Subtotal   : RD$ {sale.Subtotal,10:N2}");
        Console.WriteLine($"  Discount   : RD$ {sale.DiscountAmount,10:N2}");
        Console.WriteLine($"  ITBIS 18%  : RD$ {sale.Tax,10:N2}");
        Console.WriteLine($"  TOTAL      : RD$ {sale.Total,10:N2}");
        Console.WriteLine($"  Payment    : {sale.PaymentMethod}");
        Console.WriteLine($"  Tendered   : RD$ {sale.AmountPaid + sale.Change,10:N2}");
        Console.WriteLine($"  Change     : RD$ {sale.Change,10:N2}");
        Console.WriteLine("==============================================================");
    }

    private async Task SalesHistoryAsync()
    {
        var date = ConsoleHelper.PromptDate("Sales date");
        var sales = await _api.GetSalesAsync(date);

        ConsoleHelper.Header($"Sales from {date:yyyy-MM-dd}");
        ConsoleHelper.Table(
            new[] { "Ticket", "Time", "Customer", "Items", "Total", "Payment" },
            sales.Select(sale => new[]
            {
                sale.Number,
                sale.SaleDate.ToString("HH:mm"),
                sale.CustomerName,
                sale.Lines.Sum(line => line.Quantity).ToString(),
                $"RD$ {sale.Total:N2}",
                sale.PaymentMethod
            }));

        ConsoleHelper.Info($"Total of the day: RD$ {sales.Sum(sale => sale.Total):N2}");
        ConsoleHelper.Pause();
    }

    // Atrapa los errores de negocio del servidor y los muestra sin cerrar el programa.
    private async Task SafeAsync(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (ApiException exception)
        {
            ConsoleHelper.Error(exception.Message);
            ConsoleHelper.Pause();
        }
        catch (HttpRequestException)
        {
            ConsoleHelper.Error($"Cannot reach the API at {Settings.ApiBaseUrl}.");
            ConsoleHelper.Pause();
        }
    }

    private static void SayGoodbye()
    {
        ConsoleHelper.Banner();
        Console.WriteLine("  Session closed. Thanks for using PolarScoop.");
        Console.WriteLine();
    }
}
