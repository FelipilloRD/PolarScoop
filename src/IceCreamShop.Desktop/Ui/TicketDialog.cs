using IceCreamShop.Application.Dtos;

namespace IceCreamShop.Desktop.Ui;

/// <summary>
/// Detalle de una venta registrada: productos, cantidades, precios y totales.
/// Solo lee el tiquete que ya devuelve el servidor; no recalcula nada.
/// </summary>
public sealed class TicketDialog : Form
{
    private readonly DataGridView _linesGrid = Theme.Grid();

    public TicketDialog(SaleDto sale)
    {
        Theme.Apply(this);
        Text = $"Tiquete {sale.Number}";
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        MaximizeBox = false;
        ClientSize = new Size(720, 580);
        MinimumSize = new Size(620, 480);

        var header = new Panel { Dock = DockStyle.Top, Height = 74, BackColor = Theme.Ink, Padding = new Padding(20, 0, 20, 0) };
        var title = Theme.Label($"Tiquete {sale.Number}", new Font("Segoe UI Semibold", 14f), Color.White);
        title.Location = new Point(20, 12);
        var subtitle = Theme.Label(
            $"{sale.SaleDate:dd/MM/yyyy HH:mm}  -  {sale.EmployeeName}",
            Theme.Body,
            Color.FromArgb(203, 213, 225));
        subtitle.Location = new Point(20, 44);
        header.Controls.Add(title);
        header.Controls.Add(subtitle);

        // Datos de cabecera del tiquete.
        var info = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 2, Padding = new Padding(0, 0, 0, 8) };
        info.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
        info.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        AddRow(info, 0, "Cliente", sale.CustomerName);
        AddRow(info, 1, "Atendido por", sale.EmployeeName);
        AddRow(info, 2, "Pago", sale.PaymentMethod);
        AddRow(info, 3, "Estado", sale.Status);

        Theme.Columns(_linesGrid, "Producto", "Cant.", "Precio", "Total");
        foreach (var line in sale.Lines)
        {
            _linesGrid.Rows.Add(
                line.ProductName,
                line.Quantity,
                $"RD$ {line.UnitPrice:N2}",
                $"RD$ {line.LineTotal:N2}");
        }

        // Totales tal como quedaron guardados en la venta.
        var totals = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 2, Padding = new Padding(0, 8, 0, 0) };
        totals.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
        totals.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
        AddRow(totals, 0, "Subtotal", $"RD$ {sale.Subtotal:N2}");
        AddRow(totals, 1, "Descuento", $"RD$ {sale.DiscountAmount:N2}");
        AddRow(totals, 2, "ITBIS 18%", $"RD$ {sale.Tax:N2}");
        AddRow(totals, 3, "TOTAL", $"RD$ {sale.Total:N2}", Theme.Value, Theme.AccentDark);
        AddRow(totals, 4, "Recibido", $"RD$ {sale.AmountPaid:N2}");
        AddRow(totals, 5, "Devuelta", $"RD$ {sale.Change:N2}");

        var closeButton = Theme.Primary("Cerrar");
        closeButton.Dock = DockStyle.Right;
        closeButton.Width = 130;
        closeButton.Click += (_, _) => Close();

        var closePanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0) };
        closePanel.Controls.Add(closeButton);

        var body = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            BackColor = Theme.Back,
            Padding = new Padding(16, 12, 16, 12)
        };
        body.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        body.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        body.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        body.Controls.Add(info, 0, 0);
        body.Controls.Add(_linesGrid, 0, 1);
        body.Controls.Add(totals, 0, 2);
        body.Controls.Add(closePanel, 0, 3);

        Controls.Add(body);
        Controls.Add(header);
    }

    private static void AddRow(
        TableLayoutPanel table,
        int row,
        string caption,
        string value,
        Font? font = null,
        Color? color = null)
    {
        table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        table.Controls.Add(Theme.Label(caption, Theme.BodyBold, Theme.Muted), 0, row);
        table.Controls.Add(Theme.Label(value, font ?? Theme.BodyBold, color), 1, row);
    }
}
