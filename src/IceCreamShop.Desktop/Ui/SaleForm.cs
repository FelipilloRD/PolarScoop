using IceCreamShop.Application.Dtos;
using IceCreamShop.Client;
using IceCreamShop.Desktop.Ui;

namespace IceCreamShop.Desktop.Ui;

/// <summary>
/// Caja de venta: se elige cliente, se agregan productos y se cobra.
/// El servidor recalcula precios, descuento e ITBIS; aqui solo se muestra el estimado.
/// </summary>
public sealed class SaleForm : Form
{
    private const decimal TaxRate = 0.18m;

    private readonly ApiClient _api;
    private readonly int _employeeId;

    private readonly List<CustomerDto> _customers = new();
    private readonly List<CartLine> _cart = new();

    private readonly ComboBox _customer = new() { Width = 330, DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.Body };
    private readonly TextBox _search = new() { Width = 190, Font = Theme.Body };
    private readonly DataGridView _productGrid = Theme.Grid();
    private readonly DataGridView _cartGrid = Theme.Grid();
    private readonly NumericUpDown _quantity = new() { Minimum = 1, Maximum = 99, Value = 1, Width = 60 };
    private readonly ComboBox _payment = new() { Width = 110, DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.Body };
    private readonly TextBox _received = new() { Width = 110, Font = Theme.Body };
    private readonly TextBox _last4 = new() { Width = 90, Font = Theme.Body, MaxLength = 4 };
    private readonly Label _receivedLabel = Theme.Label("Recibido:", Theme.BodyBold);
    private readonly Label _cardLabel = Theme.Label("Tarjeta (4):", Theme.BodyBold);

    private readonly Label _subtotal = Theme.Label("RD$ 0.00", Theme.BodyBold);
    private readonly Label _discount = Theme.Label("RD$ 0.00", Theme.BodyBold);
    private readonly Label _tax = Theme.Label("RD$ 0.00", Theme.BodyBold);
    private readonly Label _total = Theme.Label("RD$ 0.00", Theme.Value, Theme.AccentDark);

    public SaleForm(ApiClient api, int employeeId)
    {
        _api = api;
        _employeeId = employeeId;

        Theme.Apply(this);
        Text = "Nueva venta";
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        ClientSize = new Size(1060, 700);
        MinimumSize = new Size(900, 620);

        var header = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Theme.Ink, Padding = new Padding(20, 0, 20, 0) };
        var title = Theme.Label("Nueva venta", new Font("Segoe UI Semibold", 14f), Color.White);
        title.Location = new Point(20, 14);
        header.Controls.Add(title);

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            BackColor = Theme.Back
        };

        // ---- Catalogo ----
        Theme.Columns(_productGrid, "ID", "Codigo", "Nombre", "Precio", "Stock");
        _productGrid.CellDoubleClick += (_, _) => AddToCart();

        var catalogBar = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            WrapContents = true,
            Padding = new Padding(0, 0, 0, 8)
        };
        catalogBar.Controls.Add(Theme.Label("Buscar:", Theme.BodyBold));
        catalogBar.Controls.Add(_search);
        var searchButton = Theme.Secondary("Buscar");
        searchButton.Click += async (_, _) => await RunAsync(() => LoadProductsAsync(_search.Text));
        catalogBar.Controls.Add(searchButton);
        _search.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await RunAsync(() => LoadProductsAsync(_search.Text));
            }
        };

        var catalogLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        catalogLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        catalogLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        catalogLayout.Controls.Add(catalogBar, 0, 0);
        catalogLayout.Controls.Add(_productGrid, 0, 1);
        split.Panel1.Controls.Add(catalogLayout);

        // ---- Carrito y cobro ----
        Theme.Columns(_cartGrid, "Producto", "Cantidad", "Precio", "Total");

        var customerRow = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = false, Padding = new Padding(0, 0, 0, 8) };
        customerRow.Controls.Add(Theme.Label("Cliente:", Theme.BodyBold));
        customerRow.Controls.Add(_customer);

        var cartActions = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = false, Padding = new Padding(0, 8, 0, 8) };
        cartActions.Controls.Add(Theme.Label("Cantidad:", Theme.BodyBold));
        cartActions.Controls.Add(_quantity);
        var addButton = Theme.Primary("Agregar");
        addButton.Click += (_, _) => AddToCart();
        var removeButton = Theme.DangerButton("Quitar");
        removeButton.Click += (_, _) => RemoveFromCart();
        cartActions.Controls.Add(addButton);
        cartActions.Controls.Add(removeButton);

        var totals = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 2, Padding = new Padding(0, 6, 0, 6) };
        totals.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
        totals.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        AddTotalRow(totals, 0, "Subtotal:", _subtotal);
        AddTotalRow(totals, 1, "Descuento:", _discount);
        AddTotalRow(totals, 2, "ITBIS 18%:", _tax);
        AddTotalRow(totals, 3, "TOTAL:", _total);

        var payRow = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true, Padding = new Padding(0, 4, 0, 8) };
        payRow.Controls.Add(Theme.Label("Pago:", Theme.BodyBold));
        payRow.Controls.Add(_payment);
        payRow.Controls.Add(_receivedLabel);
        payRow.Controls.Add(_received);
        payRow.Controls.Add(_cardLabel);
        payRow.Controls.Add(_last4);

        var sellButton = Theme.Primary("Cobrar venta");
        sellButton.Dock = DockStyle.Fill;
        sellButton.Height = 52;
        sellButton.Font = new Font("Segoe UI Semibold", 12f);
        sellButton.Click += async (_, _) => await RunAsync(CompleteSaleAsync);

        var right = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 7, Padding = new Padding(14, 0, 0, 0) };
        right.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        right.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        right.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        right.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        right.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        right.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
        right.Controls.Add(customerRow, 0, 0);
        right.Controls.Add(Theme.Label("Carrito", Theme.Section), 0, 1);
        right.Controls.Add(_cartGrid, 0, 2);
        right.Controls.Add(cartActions, 0, 3);
        right.Controls.Add(totals, 0, 4);
        right.Controls.Add(payRow, 0, 5);
        right.Controls.Add(sellButton, 0, 6);
        split.Panel2.Controls.Add(right);

        Controls.Add(split);
        Controls.Add(header);

        _payment.Items.AddRange(new object[] { "Cash", "Card" });
        _payment.SelectedIndex = 0;
        _payment.SelectedIndexChanged += (_, _) => UpdatePaymentFields();
        UpdatePaymentFields();
        _customer.SelectedIndexChanged += (_, _) => Recalculate();

        Shown += async (_, _) =>
        {
            // Los minimos y la posicion del splitter solo son validos con la ventana ya medida.
            split.Panel1MinSize = 360;
            split.Panel2MinSize = 360;

            if (split.Width > split.Panel1MinSize + split.Panel2MinSize)
            {
                split.SplitterDistance = Math.Clamp(
                    split.Width * 55 / 100,
                    split.Panel1MinSize,
                    split.Width - split.Panel2MinSize);
            }

            await RunAsync(LoadAsync);
        };
    }

    public bool SaleCompleted { get; private set; }

    private async Task LoadAsync()
    {
        var customers = await _api.GetCustomersAsync();
        var products = await _api.SearchProductsAsync();

        _customers.Clear();
        _customers.AddRange(customers);

        _customer.Items.Clear();
        _customer.Items.Add("Cliente de paso");
        foreach (var customer in _customers)
        {
            _customer.Items.Add($"{customer.FullName} ({customer.CustomerType})");
        }

        _customer.SelectedIndex = 0;
        FillProducts(products);
        Recalculate();
    }

    private async Task LoadProductsAsync(string? term)
    {
        FillProducts(await _api.SearchProductsAsync(term));
    }

    private void FillProducts(List<ProductDto> products)
    {
        _productGrid.Rows.Clear();
        foreach (var product in products)
        {
            var index = _productGrid.Rows.Add(
                product.Id,
                product.Code,
                product.Name,
                $"RD$ {product.UnitPrice:N2}",
                product.Stock);

            _productGrid.Rows[index].Tag = product;
        }
    }

    private void AddToCart()
    {
        if (_productGrid.CurrentRow?.Tag is not ProductDto product)
        {
            Theme.Error(this, "Selecciona un producto de la lista.");
            return;
        }

        var quantity = (int)_quantity.Value;
        var already = _cart.Where(line => line.ProductId == product.Id).Sum(line => line.Quantity);

        if (product.Stock < already + quantity)
        {
            Theme.Error(this, $"Solo quedan {product.Stock} unidades de '{product.Name}'.");
            return;
        }

        var existing = _cart.FirstOrDefault(line => line.ProductId == product.Id);
        if (existing is null)
        {
            _cart.Add(new CartLine(product.Id, product.Name, product.UnitPrice, quantity));
        }
        else
        {
            existing.Quantity += quantity;
        }

        RefreshCart();
    }

    private void RemoveFromCart()
    {
        if (_cartGrid.CurrentRow?.Tag is not int position || position < 0 || position >= _cart.Count)
        {
            return;
        }

        _cart.RemoveAt(position);
        RefreshCart();
    }

    private void RefreshCart()
    {
        _cartGrid.Rows.Clear();
        for (var index = 0; index < _cart.Count; index++)
        {
            var line = _cart[index];
            var row = _cartGrid.Rows.Add(line.Name, line.Quantity, $"RD$ {line.UnitPrice:N2}", $"RD$ {line.Total:N2}");
            _cartGrid.Rows[row].Tag = index;
        }

        Recalculate();
    }

    // Estimado en pantalla. El total real lo confirma el servidor al cobrar.
    private void Recalculate()
    {
        var subtotal = _cart.Sum(line => line.Total);
        var rate = SelectedCustomer()?.DiscountRate ?? 0m;
        var discount = Math.Round(subtotal * rate, 2);
        var tax = Math.Round((subtotal - discount) * TaxRate, 2);
        var total = Math.Round(subtotal - discount + tax, 2);

        _subtotal.Text = $"RD$ {subtotal:N2}";
        _discount.Text = $"RD$ {discount:N2}";
        _tax.Text = $"RD$ {tax:N2}";
        _total.Text = $"RD$ {total:N2}";
    }

    private CustomerDto? SelectedCustomer()
    {
        var index = _customer.SelectedIndex;

        return index <= 0 || index > _customers.Count ? null : _customers[index - 1];
    }

    private void UpdatePaymentFields()
    {
        var cash = _payment.SelectedItem?.ToString() == "Cash";

        // Solo se muestra el campo que corresponde a la forma de pago elegida.
        _received.Enabled = cash;
        _received.Visible = cash;
        _receivedLabel.Visible = cash;
        _last4.Enabled = !cash;
        _last4.Visible = !cash;
        _cardLabel.Visible = !cash;
    }

    private async Task CompleteSaleAsync()
    {
        if (_cart.Count == 0)
        {
            Theme.Error(this, "Agrega al menos un producto a la venta.");
            return;
        }

        var method = _payment.SelectedItem?.ToString() ?? "Cash";
        var cash = method == "Cash";

        var received = 0m;
        if (cash && !Numbers.TryDecimal(_received.Text, out received))
        {
            Theme.Error(this, "Escribe el efectivo recibido.");
            return;
        }

        var last4 = cash ? string.Empty : _last4.Text.Trim();
        var total = ParseAmount(_total.Text);

        if (cash && received + 0.001m < total)
        {
            Theme.Error(this, $"El efectivo recibido (RD$ {received:N2}) no cubre el total (RD$ {total:N2}).");
            return;
        }

        var request = new CreateSaleRequest(
            _employeeId,
            SelectedCustomer()?.Id,
            method,
            received,
            last4,
            0m,
            _cart.Select(line => new SaleLineRequest(line.ProductId, line.Quantity)).ToList());

        var sale = await _api.CreateSaleAsync(request);
        SaleCompleted = true;

        ShowReceipt(sale);

        _cart.Clear();
        RefreshCart();
        _received.Clear();
        _last4.Clear();
        await LoadProductsAsync(null);
    }

    private void ShowReceipt(SaleDto sale)
    {
        var lines = string.Join(
            Environment.NewLine,
            sale.Lines.Select(line => $"  {line.Quantity} x {line.ProductName}  =  RD$ {line.LineTotal:N2}"));

        var receipt =
            $"TICKET: {sale.Number}{Environment.NewLine}" +
            $"Fecha: {sale.SaleDate:yyyy-MM-dd HH:mm}{Environment.NewLine}" +
            $"Cajero: {sale.EmployeeName}{Environment.NewLine}" +
            $"Cliente: {sale.CustomerName}{Environment.NewLine}" +
            $"{new string('-', 40)}{Environment.NewLine}" +
            $"{lines}{Environment.NewLine}" +
            $"{new string('-', 40)}{Environment.NewLine}" +
            $"Subtotal:    RD$ {sale.Subtotal:N2}{Environment.NewLine}" +
            $"Descuento:   RD$ {sale.DiscountAmount:N2}{Environment.NewLine}" +
            $"ITBIS 18%:   RD$ {sale.Tax:N2}{Environment.NewLine}" +
            $"TOTAL:       RD$ {sale.Total:N2}{Environment.NewLine}" +
            $"Pago:        {sale.PaymentMethod}  (RD$ {sale.AmountPaid:N2}){Environment.NewLine}" +
            $"Cambio:      RD$ {sale.Change:N2}";

        Theme.Info(this, receipt);
    }

    private static decimal ParseAmount(string text)
    {
        var clean = text.Replace("RD$", string.Empty).Replace(" ", string.Empty);

        return Numbers.TryDecimal(clean, out var value) ? value : 0m;
    }

    private static void AddTotalRow(TableLayoutPanel table, int row, string label, Label value)
    {
        table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        table.Controls.Add(Theme.Label(label, Theme.BodyBold), 0, row);

        value.AutoSize = true;
        value.Anchor = AnchorStyles.Right;
        table.Controls.Add(value, 1, row);
    }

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

    /// <summary>
    /// Linea del carrito mientras se arma la venta.
    /// </summary>
    private sealed class CartLine
    {
        public CartLine(int productId, string name, decimal unitPrice, int quantity)
        {
            ProductId = productId;
            Name = name;
            UnitPrice = unitPrice;
            Quantity = quantity;
        }

        public int ProductId { get; }

        public string Name { get; }

        public decimal UnitPrice { get; }

        public int Quantity { get; set; }

        public decimal Total => Math.Round(UnitPrice * Quantity, 2);
    }
}
