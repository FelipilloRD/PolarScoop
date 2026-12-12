using IceCreamShop.Application.Dtos;
using IceCreamShop.Client;
using IceCreamShop.Desktop.Ui;

namespace IceCreamShop.Desktop;

/// <summary>
/// Ventana principal: tablero, sabores, productos, ventas y clientes.
/// Todo se alimenta de la API; la app nunca toca la base de datos.
/// </summary>
public sealed class MainForm : Form
{
    private readonly ApiClient _api;
    private readonly LoginResponse _session;
    private readonly bool _isManager;

    private readonly Label _salesValue;
    private readonly Label _ticketsValue;
    private readonly Label _averageValue;
    private readonly Label _productsValue;
    private readonly Label _lowProductsValue;
    private readonly Label _lowFlavorsValue;
    private readonly Label _topValue;

    private readonly DataGridView _flavorsGrid = Theme.Grid();
    private readonly DataGridView _productsGrid = Theme.Grid();
    private readonly DataGridView _salesGrid = Theme.Grid();
    private readonly DataGridView _customersGrid = Theme.Grid();

    private readonly TextBox _productSearch = new() { Width = 200, Font = Theme.Body };
    private readonly TextBox _customerSearch = new() { Width = 200, Font = Theme.Body };
    private readonly DateTimePicker _salesDate = new() { Format = DateTimePickerFormat.Short, Width = 130 };
    private readonly Label _salesTotal = Theme.Label("Total del dia: RD$ 0.00", Theme.BodyBold);
    private readonly ToolStripStatusLabel _status = new("Listo");

    public MainForm(ApiClient api, LoginResponse session)
    {
        _api = api;
        _session = session;

        // El cajero cobra y consulta; el catalogo lo administra el manager.
        _isManager = string.Equals(session.Role, "Manager", StringComparison.OrdinalIgnoreCase);

        Theme.Apply(this);
        Text = $"PolarScoop - {session.FullName} ({session.Role})";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1080, 700);
        ClientSize = new Size(1180, 760);

        // ---------- Encabezado ----------
        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 74,
            BackColor = Theme.Ink,
            Padding = new Padding(24, 0, 24, 0)
        };

        var title = Theme.Label("PolarScoop", new Font("Segoe UI Semibold", 16f), Color.White);
        title.Location = new Point(24, 14);

        var caption = Theme.Label("Control de Ventas de Helados", Theme.Body, Theme.Ice);
        caption.Location = new Point(26, 44);

        // El bloque de sesion y el boton van anclados a la derecha del encabezado.
        var sessionBox = new Panel
        {
            Dock = DockStyle.Right,
            Width = 540,
            Padding = new Padding(0, 17, 0, 17)
        };

        var user = Theme.Label($"Usuario: {session.FullName}", Theme.Body, Color.White);
        user.Location = new Point(0, 12);

        var role = Theme.Label($"Rol: {session.Role}", Theme.Body, Theme.Ice);
        role.Location = new Point(0, 36);

        var newSale = Theme.Primary("+ Nueva venta");
        newSale.Dock = DockStyle.Right;
        newSale.Width = 150;
        newSale.AutoSize = false;
        newSale.Click += async (_, _) => await OpenSaleAsync();

        sessionBox.Controls.Add(newSale);
        sessionBox.Controls.Add(user);
        sessionBox.Controls.Add(role);

        header.Controls.Add(title);
        header.Controls.Add(caption);
        header.Controls.Add(sessionBox);

        // ---------- Pestanas ----------
        var tabs = new TabControl
        {
            Dock = DockStyle.Fill,
            Font = Theme.BodyBold,
            Padding = new Point(18, 8)
        };

        var dashboard = new TabPage("Tablero") { BackColor = Theme.Back, Padding = new Padding(20) };
        var flavors = new TabPage("Sabores") { BackColor = Theme.Back, Padding = new Padding(16) };
        var products = new TabPage("Productos") { BackColor = Theme.Back, Padding = new Padding(16) };
        var sales = new TabPage("Ventas") { BackColor = Theme.Back, Padding = new Padding(16) };
        var customers = new TabPage("Clientes") { BackColor = Theme.Back, Padding = new Padding(16) };

        // Tablero
        var cards = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = true, AutoScroll = true };
        cards.Controls.Add(StatCard("Ventas de hoy", out _salesValue));
        cards.Controls.Add(StatCard("Tickets", out _ticketsValue));
        cards.Controls.Add(StatCard("Promedio por ticket", out _averageValue));
        cards.Controls.Add(StatCard("Productos activos", out _productsValue));
        cards.Controls.Add(StatCard("Productos con stock bajo", out _lowProductsValue));
        cards.Controls.Add(StatCard("Sabores con stock bajo", out _lowFlavorsValue));
        cards.Controls.Add(StatCard("Mas vendido", out _topValue));

        var dashboardToolbar = Builder(
            Theme.Secondary("Actualizar tablero"),
            Theme.Label("Se actualiza con las ventas del dia.", Theme.Body, Theme.Muted));
        ((Button)dashboardToolbar.Controls[0]).Click += async (_, _) => await RunAsync(LoadDashboardAsync);

        dashboard.Controls.Add(TabLayout(dashboardToolbar, cards));

        // Sabores
        Theme.Columns(_flavorsGrid, "ID", "Nombre", "Categoria", "Extra", "Bolas", "Estado");
        var flavorButtons = Builder(
            Theme.Secondary("Actualizar"),
            Theme.Primary("Nuevo sabor"),
            Theme.Secondary("Reponer"),
            Theme.Secondary("Activar / desactivar"));
        ((Button)flavorButtons.Controls[0]).Click += async (_, _) => await RunAsync(LoadFlavorsAsync);
        ((Button)flavorButtons.Controls[1]).Click += async (_, _) => await RunAsync(CreateFlavorAsync);
        ((Button)flavorButtons.Controls[2]).Click += async (_, _) => await RunAsync(RestockFlavorAsync);
        ((Button)flavorButtons.Controls[3]).Click += async (_, _) => await RunAsync(ToggleFlavorAsync);

        // Sin rol de manager no se edita el catalogo: los botones de alta y reposicion no aparecen.
        if (!_isManager)
        {
            HideControls(flavorButtons.Controls[1], flavorButtons.Controls[2], flavorButtons.Controls[3]);
        }

        flavors.Controls.Add(TabLayout(flavorButtons, _flavorsGrid));

        // Productos
        Theme.Columns(_productsGrid, "ID", "Codigo", "Nombre", "Tipo", "Detalle", "Precio", "Stock", "Estado");
        var productButtons = Builder(
            Theme.Label("Buscar:", Theme.BodyBold),
            _productSearch,
            Theme.Secondary("Buscar"),
            Theme.Secondary("Actualizar"),
            Theme.Primary("Nuevo helado"),
            Theme.Secondary("Nueva bebida"),
            Theme.Secondary("Reponer"),
            Theme.Secondary("Cambiar precio"),
            Theme.Secondary("Activar / desactivar"),
            Theme.Secondary("Eliminar producto"));
        ((Button)productButtons.Controls[2]).Click += async (_, _) => await RunAsync(() => LoadProductsAsync(_productSearch.Text));
        ((Button)productButtons.Controls[3]).Click += async (_, _) => await RunAsync(() => LoadProductsAsync(null));
        ((Button)productButtons.Controls[4]).Click += async (_, _) => await RunAsync(CreateIceCreamAsync);
        ((Button)productButtons.Controls[5]).Click += async (_, _) => await RunAsync(CreateBeverageAsync);
        ((Button)productButtons.Controls[6]).Click += async (_, _) => await RunAsync(RestockProductAsync);
        ((Button)productButtons.Controls[7]).Click += async (_, _) => await RunAsync(ChangePriceAsync);
        ((Button)productButtons.Controls[8]).Click += async (_, _) => await RunAsync(ToggleProductAsync);
        ((Button)productButtons.Controls[9]).Click += async (_, _) => await RunAsync(DeleteProductAsync);

        // Alta, reposicion, precio, disponibilidad y borrado quedan para el manager.
        if (!_isManager)
        {
            HideControls(
                productButtons.Controls[4],
                productButtons.Controls[5],
                productButtons.Controls[6],
                productButtons.Controls[7],
                productButtons.Controls[8],
                productButtons.Controls[9]);
        }
        _productSearch.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await RunAsync(() => LoadProductsAsync(_productSearch.Text));
            }
        };

        products.Controls.Add(TabLayout(productButtons, _productsGrid));

        // Ventas
        Theme.Columns(_salesGrid, "Ticket", "Hora", "Cliente", "Items", "Total", "Pago");
        var salesButtons = Builder(
            Theme.Label("Fecha:", Theme.BodyBold),
            _salesDate,
            Theme.Secondary("Ver ventas"),
            Theme.Secondary("Ver ticket"),
            _salesTotal);
        ((Button)salesButtons.Controls[2]).Click += async (_, _) => await RunAsync(LoadSalesAsync);
        ((Button)salesButtons.Controls[3]).Click += (_, _) => ShowTicket();
        _salesGrid.CellDoubleClick += (_, _) => ShowTicket();

        sales.Controls.Add(TabLayout(salesButtons, _salesGrid));

        // Clientes
        Theme.Columns(_customersGrid, "ID", "Nombre", "Codigo", "Telefono", "Nivel", "Puntos", "Descuento");
        var customerButtons = Builder(
            Theme.Label("Buscar:", Theme.BodyBold),
            _customerSearch,
            Theme.Secondary("Buscar"),
            Theme.Secondary("Actualizar"),
            Theme.Primary("Nuevo cliente"),
            Theme.Secondary("Subir nivel"));
        ((Button)customerButtons.Controls[2]).Click += async (_, _) => await RunAsync(() => LoadCustomersAsync(_customerSearch.Text));
        ((Button)customerButtons.Controls[3]).Click += async (_, _) => await RunAsync(() => LoadCustomersAsync(null));
        ((Button)customerButtons.Controls[4]).Click += async (_, _) => await RunAsync(CreateCustomerAsync);
        ((Button)customerButtons.Controls[5]).Click += async (_, _) => await RunAsync(UpgradeCustomerAsync);
        _customerSearch.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await RunAsync(() => LoadCustomersAsync(_customerSearch.Text));
            }
        };

        customers.Controls.Add(TabLayout(customerButtons, _customersGrid));

        tabs.TabPages.Add(dashboard);
        tabs.TabPages.Add(flavors);
        tabs.TabPages.Add(products);
        tabs.TabPages.Add(sales);
        tabs.TabPages.Add(customers);

        tabs.SelectedIndexChanged += async (_, _) =>
        {
            // Al entrar a una pestana se refresca su contenido.
            switch (tabs.SelectedTab?.Text)
            {
                case "Ventas":
                    await RunAsync(LoadSalesAsync);
                    break;
                case "Clientes":
                    await RunAsync(() => LoadCustomersAsync(null));
                    break;
            }
        };

        var statusStrip = new StatusStrip { BackColor = Theme.Surface };
        statusStrip.Items.Add(_status);

        Controls.Add(tabs);
        Controls.Add(header);
        Controls.Add(statusStrip);

        Shown += async (_, _) =>
        {
            await RunAsync(async () =>
            {
                await LoadDashboardAsync();
                await LoadFlavorsAsync();
                await LoadProductsAsync(null);
                await LoadCustomersAsync(null);
                await LoadSalesAsync();
            });
        };

        FormClosing += (_, e) =>
        {
            if (!Theme.Confirm(this, "Seguro que quieres cerrar PolarScoop?"))
            {
                e.Cancel = true;
            }
        };
    }

    // ---------------- Carga de datos ----------------

    private async Task LoadDashboardAsync()
    {
        var dashboard = await _api.GetDashboardAsync();

        _salesValue.Text = $"RD$ {dashboard.TodaySales:N2}";
        _ticketsValue.Text = dashboard.TodayTickets.ToString();
        _averageValue.Text = $"RD$ {dashboard.AverageTicket:N2}";
        _productsValue.Text = dashboard.ActiveProducts.ToString();
        _lowProductsValue.Text = dashboard.LowStockProducts.ToString();
        _lowFlavorsValue.Text = dashboard.LowStockFlavors.ToString();
        _topValue.Text = dashboard.TopFlavor;
        Say($"Tablero actualizado: RD$ {dashboard.TodaySales:N2} en {dashboard.TodayTickets} tickets.");
    }

    private async Task LoadFlavorsAsync()
    {
        var flavors = await _api.GetFlavorsAsync();

        _flavorsGrid.Rows.Clear();
        foreach (var flavor in flavors)
        {
            var index = _flavorsGrid.Rows.Add(
                flavor.Id,
                flavor.Name,
                flavor.Category,
                $"RD$ {flavor.ExtraCost:N2}",
                flavor.StockInScoops,
                flavor.IsAvailable ? "Disponible" : "Agotado");

            _flavorsGrid.Rows[index].Tag = flavor.Id;
        }
    }

    private async Task LoadProductsAsync(string? term)
    {
        var products = await _api.SearchProductsAsync(term);

        _productsGrid.Rows.Clear();
        foreach (var product in products)
        {
            var index = _productsGrid.Rows.Add(
                product.Id,
                product.Code,
                product.Name,
                product.Kind,
                product.Detail,
                $"RD$ {product.UnitPrice:N2}",
                product.Stock,
                product.IsActive ? "Activo" : "Inactivo");

            _productsGrid.Rows[index].Tag = product.Id;
        }
    }

    private async Task LoadSalesAsync()
    {
        var date = _salesDate.Value.Date;
        var sales = await _api.GetSalesAsync(date);

        _salesGrid.Rows.Clear();
        foreach (var sale in sales)
        {
            var index = _salesGrid.Rows.Add(
                sale.Number,
                sale.SaleDate.ToString("HH:mm"),
                sale.CustomerName,
                sale.Lines.Sum(line => line.Quantity),
                $"RD$ {sale.Total:N2}",
                sale.PaymentMethod);

            // El detalle del ticket viaja pegado a la fila.
            _salesGrid.Rows[index].Tag = sale;
        }

        _salesTotal.Text = $"Total del dia: RD$ {sales.Sum(sale => sale.Total):N2}";
        Say($"{sales.Count} ventas del {date:dd/MM/yyyy}.");
    }

    private void ShowTicket()
    {
        if (_salesGrid.CurrentRow?.Tag is not SaleDto sale)
        {
            Theme.Error(this, "Selecciona una venta de la tabla.");
            return;
        }

        using var dialog = new TicketDialog(sale);
        dialog.ShowDialog(this);
    }

    private async Task LoadCustomersAsync(string? term)
    {
        var customers = await _api.GetCustomersAsync(term);

        _customersGrid.Rows.Clear();
        foreach (var customer in customers)
        {
            var index = _customersGrid.Rows.Add(
                customer.Id,
                customer.FullName,
                customer.Code,
                customer.Phone,
                customer.CustomerType,
                customer.LoyaltyPoints,
                $"{customer.DiscountRate:P0}");

            _customersGrid.Rows[index].Tag = customer.Id;
        }
    }

    // ---------------- Acciones de sabores ----------------

    private async Task CreateFlavorAsync()
    {
        using var dialog = new InputDialog(
            "Nuevo sabor",
            "Categoria: Cream, Fruit o Special",
            ("name", "Nombre", string.Empty),
            ("category", "Categoria", "Cream"),
            ("stock", "Bolas en existencia", "0"),
            ("extra", "Costo extra", "0"));

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        if (!Numbers.TryInt(dialog.Value("stock"), out var stock) || !Numbers.TryDecimal(dialog.Value("extra"), out var extra))
        {
            Theme.Error(this, "Las bolas y el costo extra deben ser numeros.");
            return;
        }

        var flavor = await _api.CreateFlavorAsync(
            new CreateFlavorRequest(dialog.Value("name"), dialog.Value("category"), stock, extra));

        Theme.Info(this, $"Sabor '{flavor.Name}' creado.");
        await LoadFlavorsAsync();
    }

    private async Task RestockFlavorAsync()
    {
        if (!TrySelectedId(_flavorsGrid, out var id))
        {
            Theme.Error(this, "Selecciona un sabor de la tabla.");
            return;
        }

        using var dialog = new InputDialog("Reponer sabor", null, ("scoops", "Bolas a sumar", "10"));
        if (dialog.ShowDialog(this) != DialogResult.OK || !Numbers.TryInt(dialog.Value("scoops"), out var scoops))
        {
            return;
        }

        var flavor = await _api.RestockFlavorAsync(id, scoops);
        Theme.Info(this, $"{flavor.Name} ahora tiene {flavor.StockInScoops} bolas.");
        await LoadFlavorsAsync();
    }

    private async Task ToggleFlavorAsync()
    {
        if (!TrySelectedId(_flavorsGrid, out var id))
        {
            Theme.Error(this, "Selecciona un sabor de la tabla.");
            return;
        }

        var available = !(bool)_flavorsGrid.CurrentRow!.Cells[5].Value!.ToString()!.StartsWith("Disponible");
        var flavor = await _api.SetFlavorAvailabilityAsync(id, available);

        Theme.Info(this, $"{flavor.Name} ahora esta {(flavor.IsAvailable ? "disponible" : "agotado")}.");
        await LoadFlavorsAsync();
    }

    // ---------------- Acciones de productos ----------------

    private async Task CreateIceCreamAsync()
    {
        var flavors = await _api.GetFlavorsAsync();
        var hint = "ID de sabor: " + string.Join(", ", flavors.Select(flavor => $"{flavor.Id}={flavor.Name}"));
        var defaultFlavor = flavors.FirstOrDefault()?.Id.ToString() ?? "1";

        using var dialog = new InputDialog(
            "Nuevo helado",
            hint,
            ("code", "Codigo", "HEL-010"),
            ("name", "Nombre", string.Empty),
            ("price", "Precio base", "0"),
            ("stock", "Existencia", "0"),
            ("scoops", "Bolas por unidad (1-4)", "2"),
            ("presentation", "Presentacion (Cup/Cone/Waffle)", "Cup"),
            ("flavor", "ID del sabor", defaultFlavor));

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        if (!Numbers.TryDecimal(dialog.Value("price"), out var price)
            || !Numbers.TryInt(dialog.Value("stock"), out var stock)
            || !Numbers.TryInt(dialog.Value("scoops"), out var scoops)
            || !Numbers.TryInt(dialog.Value("flavor"), out var flavorId))
        {
            Theme.Error(this, "Precio, existencia, bolas y sabor deben ser numeros.");
            return;
        }

        var product = await _api.CreateIceCreamAsync(new CreateIceCreamRequest(
            dialog.Value("code"),
            dialog.Value("name"),
            price,
            stock,
            scoops,
            dialog.Value("presentation"),
            flavorId));

        Theme.Info(this, $"Helado '{product.Name}' creado a RD$ {product.UnitPrice:N2}.");
        await LoadProductsAsync(null);
    }

    private async Task CreateBeverageAsync()
    {
        using var dialog = new InputDialog(
            "Nueva bebida",
            null,
            ("code", "Codigo", "BEB-010"),
            ("name", "Nombre", string.Empty),
            ("price", "Precio", "0"),
            ("stock", "Existencia", "0"),
            ("brand", "Marca", string.Empty),
            ("volume", "Volumen en ml", "355"));

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        if (!Numbers.TryDecimal(dialog.Value("price"), out var price)
            || !Numbers.TryInt(dialog.Value("stock"), out var stock)
            || !Numbers.TryInt(dialog.Value("volume"), out var volume))
        {
            Theme.Error(this, "Precio, existencia y volumen deben ser numeros.");
            return;
        }

        var product = await _api.CreateBeverageAsync(new CreateBeverageRequest(
            dialog.Value("code"),
            dialog.Value("name"),
            price,
            stock,
            dialog.Value("brand"),
            volume));

        Theme.Info(this, $"Bebida '{product.Name}' creada a RD$ {product.UnitPrice:N2}.");
        await LoadProductsAsync(null);
    }

    private async Task RestockProductAsync()
    {
        if (!TrySelectedId(_productsGrid, out var id))
        {
            Theme.Error(this, "Selecciona un producto de la tabla.");
            return;
        }

        using var dialog = new InputDialog("Reponer producto", null, ("quantity", "Unidades a sumar", "10"));
        if (dialog.ShowDialog(this) != DialogResult.OK || !Numbers.TryInt(dialog.Value("quantity"), out var quantity))
        {
            return;
        }

        var product = await _api.RestockProductAsync(id, quantity);
        Theme.Info(this, $"{product.Name} ahora tiene {product.Stock} unidades.");
        await LoadProductsAsync(null);
    }

    private async Task ChangePriceAsync()
    {
        if (!TrySelectedId(_productsGrid, out var id))
        {
            Theme.Error(this, "Selecciona un producto de la tabla.");
            return;
        }

        using var dialog = new InputDialog("Cambiar precio", null, ("price", "Nuevo precio base", "0"));
        if (dialog.ShowDialog(this) != DialogResult.OK || !Numbers.TryDecimal(dialog.Value("price"), out var price))
        {
            return;
        }

        var product = await _api.UpdatePriceAsync(id, price);
        Theme.Info(this, $"{product.Name} ahora se vende a RD$ {product.UnitPrice:N2}.");
        await LoadProductsAsync(null);
    }

    private async Task ToggleProductAsync()
    {
        if (!TrySelectedId(_productsGrid, out var id))
        {
            Theme.Error(this, "Selecciona un producto de la tabla.");
            return;
        }

        var active = !_productsGrid.CurrentRow!.Cells[7].Value!.ToString()!.Equals("Activo");
        var product = await _api.SetProductActiveAsync(id, active);

        Theme.Info(this, $"{product.Name} ahora esta {(product.IsActive ? "activo" : "inactivo")}.");
        await LoadProductsAsync(null);
    }

    private async Task DeleteProductAsync()
    {
        if (!TrySelectedId(_productsGrid, out var id))
        {
            Theme.Error(this, "Selecciona un producto de la tabla.");
            return;
        }

        var name = _productsGrid.CurrentRow!.Cells[2].Value?.ToString() ?? "el producto";

        if (!Theme.Confirm(this, $"Eliminar '{name}' del catalogo? No se puede deshacer."))
        {
            return;
        }

        // El servidor rechaza el borrado si el producto ya tiene ventas.
        var product = await _api.DeleteProductAsync(id);

        Theme.Info(this, $"{product.Name} se elimino del catalogo.");
        await LoadProductsAsync(null);
    }

    // ---------------- Acciones de clientes ----------------

    private async Task CreateCustomerAsync()
    {
        using var dialog = new InputDialog(
            "Nuevo cliente",
            "Solo se piden nombre y contacto. El codigo lo asigna el sistema.",
            ("firstName", "Nombre", string.Empty),
            ("lastName", "Apellido", string.Empty),
            ("phone", "Telefono", string.Empty),
            ("email", "Correo", string.Empty),
            ("level", "Nivel (Regular, Frequent o Vip)", "Regular"));

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var customer = await _api.CreateCustomerAsync(new CreateCustomerRequest(
            dialog.Value("firstName"),
            dialog.Value("lastName"),
            dialog.Value("phone"),
            dialog.Value("email"),
            dialog.Value("level")));

        Theme.Info(this, $"Cliente '{customer.FullName}' creado como {customer.Code} con {customer.DiscountRate:P0} de descuento.");
        await LoadCustomersAsync(null);
    }

    private async Task UpgradeCustomerAsync()
    {
        if (!TrySelectedId(_customersGrid, out var id))
        {
            Theme.Error(this, "Selecciona un cliente de la tabla.");
            return;
        }

        using var dialog = new InputDialog("Subir nivel", "Nivel: Frequent o Vip", ("level", "Nuevo nivel", "Vip"));
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var customer = await _api.UpgradeCustomerAsync(id, dialog.Value("level"));
        Theme.Info(this, $"{customer.FullName} ahora es {customer.CustomerType}.");
        await LoadCustomersAsync(null);
    }

    // ---------------- Venta ----------------

    private async Task OpenSaleAsync()
    {
        using var sale = new SaleForm(_api, _session.EmployeeId);
        sale.ShowDialog(this);

        if (sale.SaleCompleted)
        {
            await RunAsync(async () =>
            {
                await LoadDashboardAsync();
                await LoadProductsAsync(null);
                await LoadFlavorsAsync();
            });
        }
    }

    // ---------------- Utilidades ----------------

    private async Task RunAsync(Func<Task> action)
    {
        try
        {
            UseWaitCursor = true;
            await action();
        }
        catch (ApiException exception)
        {
            Theme.Error(this, exception.Message);
        }
        catch (HttpRequestException)
        {
            Theme.Error(this, $"No se pudo conectar con el servidor en {Settings.ApiBaseUrl}.");
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private void Say(string message)
    {
        _status.Text = message;
    }

    private static bool TrySelectedId(DataGridView grid, out int id)
    {
        id = 0;

        return grid.CurrentRow?.Tag is int value && (id = value) > 0;
    }

    private static Panel StatCard(string title, out Label value)
    {
        var card = new Panel
        {
            Width = 250,
            Height = 120,
            BackColor = Theme.Surface,
            BorderStyle = BorderStyle.FixedSingle,
            Margin = new Padding(0, 0, 16, 16),
            Padding = new Padding(18)
        };

        var caption = Theme.Label(title, Theme.Body, Theme.Muted);
        caption.Location = new Point(18, 16);

        var number = Theme.Label("-", Theme.Value);
        number.Location = new Point(18, 46);
        number.AutoSize = false;
        number.Width = 214;
        number.Height = 40;
        number.AutoEllipsis = true;

        card.Controls.Add(caption);
        card.Controls.Add(number);
        value = number;

        return card;
    }

    private static FlowLayoutPanel Builder(params Control[] controls)
    {
        var bar = new FlowLayoutPanel
        {
            AutoSize = true,
            Dock = DockStyle.Fill,
            WrapContents = true,
            Padding = new Padding(0, 0, 0, 10),
            Margin = new Padding(0)
        };

        bar.Controls.AddRange(controls);

        return bar;
    }

    // Oculta acciones que no le tocan al rol de la sesion sin mover los indices del arreglo.
    private static void HideControls(params Control[] controls)
    {
        foreach (var control in controls)
        {
            control.Visible = false;
        }
    }

    private static TableLayoutPanel TabLayout(Control toolbar, Control grid)
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };

        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.Controls.Add(toolbar, 0, 0);
        layout.Controls.Add(grid, 0, 1);

        return layout;
    }
}
