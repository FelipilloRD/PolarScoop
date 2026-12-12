namespace IceCreamShop.Desktop.Ui;

/// <summary>
/// Formulario generico de captura: arma una fila por campo y devuelve los valores escritos.
/// Evita repetir un formulario distinto para cada alta del sistema.
/// </summary>
public sealed class InputDialog : Form
{
    private readonly Dictionary<string, TextBox> _boxes = new();

    public InputDialog(string title, string? hint, params (string Key, string Label, string Value)[] fields)
    {
        Text = title;
        Theme.Apply(this);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(460, 120 + fields.Length * 34 + (hint is null ? 0 : 34));

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            Padding = new Padding(18),
            AutoSize = false
        };

        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var row = 0;

        if (!string.IsNullOrWhiteSpace(hint))
        {
            var note = Theme.Label(hint, Theme.Body, Theme.Muted);
            note.MaximumSize = new Size(400, 0);
            layout.Controls.Add(note, 0, row);
            layout.SetColumnSpan(note, 2);
            row++;
        }

        foreach (var (key, label, value) in fields)
        {
            layout.Controls.Add(Theme.Label(label), 0, row);

            var box = new TextBox
            {
                Text = value,
                Dock = DockStyle.Fill,
                Font = Theme.Body,
                Margin = new Padding(0, 4, 0, 4)
            };

            _boxes[key] = box;
            layout.Controls.Add(box, 1, row);
            row++;
        }

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            FlowDirection = FlowDirection.RightToLeft,
            Height = 56,
            Padding = new Padding(18, 10, 18, 10)
        };

        var cancel = Theme.Secondary("Cancelar");
        cancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        var accept = Theme.Primary("Aceptar");
        accept.Click += (_, _) => { DialogResult = DialogResult.OK; Close(); };

        buttons.Controls.Add(cancel);
        buttons.Controls.Add(accept);

        Controls.Add(layout);
        Controls.Add(buttons);

        AcceptButton = accept;
        CancelButton = cancel;
    }

    public string Value(string key)
    {
        return _boxes.TryGetValue(key, out var box) ? box.Text.Trim() : string.Empty;
    }
}
