using System.Globalization;

namespace IceCreamShop.Desktop.Ui;

/// <summary>
/// Colores, fuentes y controles compartidos para que toda la app se vea igual.
/// </summary>
public static class Theme
{
    public static readonly Color Ink = Color.FromArgb(15, 23, 42);
    public static readonly Color Muted = Color.FromArgb(100, 116, 139);
    public static readonly Color Accent = Color.FromArgb(14, 165, 233);
    public static readonly Color AccentDark = Color.FromArgb(3, 105, 161);
    public static readonly Color Surface = Color.White;
    public static readonly Color Back = Color.FromArgb(241, 245, 249);
    public static readonly Color Line = Color.FromArgb(226, 232, 240);
    public static readonly Color Ok = Color.FromArgb(22, 163, 74);
    public static readonly Color Danger = Color.FromArgb(220, 38, 38);

    public static readonly Font Body = new("Segoe UI", 9.75f);
    public static readonly Font BodyBold = new("Segoe UI Semibold", 9.75f);
    public static readonly Font Title = new("Segoe UI Semibold", 20f);
    public static readonly Font Subtitle = new("Segoe UI", 9.75f);
    public static readonly Font Section = new("Segoe UI Semibold", 13f);
    public static readonly Font Value = new("Segoe UI Semibold", 16f);

    public static void Apply(Form form)
    {
        form.Font = Body;
        form.BackColor = Back;
        form.ForeColor = Ink;
    }

    public static Button Primary(string text)
    {
        return MakeButton(text, Accent, Color.White);
    }

    public static Button Secondary(string text)
    {
        return MakeButton(text, Color.FromArgb(226, 232, 240), Ink);
    }

    public static Button DangerButton(string text)
    {
        return MakeButton(text, Color.FromArgb(254, 226, 226), Danger);
    }

    private static Button MakeButton(string text, Color back, Color fore)
    {
        return new Button
        {
            Text = text,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(14, 7, 14, 7),
            FlatStyle = FlatStyle.Flat,
            FlatAppearance = { BorderSize = 0 },
            BackColor = back,
            ForeColor = fore,
            Font = BodyBold,
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 8, 0)
        };
    }

    public static Label Label(string text, Font? font = null, Color? color = null)
    {
        return new Label
        {
            Text = text,
            Font = font ?? Body,
            ForeColor = color ?? Ink,
            AutoSize = true,
            Margin = new Padding(0, 4, 0, 4)
        };
    }

    public static DataGridView Grid()
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            RowHeadersVisible = false,
            BackgroundColor = Surface,
            BorderStyle = BorderStyle.None,
            EnableHeadersVisualStyles = false,
            GridColor = Line,
            Font = Body
        };

        grid.ColumnHeadersDefaultCellStyle.BackColor = Back;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Ink;
        grid.ColumnHeadersDefaultCellStyle.Font = BodyBold;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Back;
        grid.ColumnHeadersHeight = 34;
        grid.RowTemplate.Height = 30;
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 253);

        return grid;
    }

    public static void Columns(DataGridView grid, params string[] headers)
    {
        grid.Columns.Clear();

        foreach (var header in headers)
        {
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = header,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });
        }
    }

    public static Panel Toolbar()
    {
        return new Panel
        {
            Dock = DockStyle.Top,
            Height = 52,
            Padding = new Padding(16, 10, 16, 10),
            BackColor = Surface
        };
    }

    public static FlowLayoutPanel Row()
    {
        return new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            AutoScroll = true
        };
    }

    public static void Error(IWin32Window owner, string message)
    {
        MessageBox.Show(owner, message, "PolarScoop", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    public static void Info(IWin32Window owner, string message)
    {
        MessageBox.Show(owner, message, "PolarScoop", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    public static bool Confirm(IWin32Window owner, string message)
    {
        return MessageBox.Show(owner, message, "PolarScoop", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            == DialogResult.Yes;
    }
}

/// <summary>
/// Conversion de texto a numeros aceptando coma o punto decimal.
/// </summary>
public static class Numbers
{
    public static bool TryInt(string text, out int value)
    {
        return int.TryParse(text, NumberStyles.Integer, CultureInfo.CurrentCulture, out value)
            || int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
    }

    public static bool TryDecimal(string text, out decimal value)
    {
        return decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out value)
            || decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
    }
}
