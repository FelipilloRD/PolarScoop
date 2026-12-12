using IceCreamShop.Application.Dtos;
using IceCreamShop.Client;
using IceCreamShop.Desktop.Ui;

namespace IceCreamShop.Desktop;

/// <summary>
/// Ventana de acceso. Valida el empleado contra la API y entrega el token de sesion.
/// </summary>
public sealed class LoginForm : Form
{
    private readonly TextBox _user;
    private readonly TextBox _password;
    private readonly Button _login;
    private readonly Label _status;

    public LoginForm()
    {
        Theme.Apply(this);
        Text = "PolarScoop - Acceso";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        ClientSize = new Size(470, 560);
        BackColor = Theme.Surface;

        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 170,
            BackColor = Theme.Ink,
            Padding = new Padding(32, 28, 32, 20)
        };

        var title = Theme.Label("PolarScoop", Theme.Title, Color.White);
        title.Location = new Point(32, 40);

        var subtitle = Theme.Label("Control de Ventas de Helados", Theme.Subtitle, Color.FromArgb(148, 163, 184));
        subtitle.Location = new Point(34, 82);

        var source = Theme.Label(
            $"Servidor: {Settings.ApiBaseUrl}",
            Theme.Body,
            Color.FromArgb(125, 211, 252));
        source.Location = new Point(34, 116);

        header.Controls.Add(title);
        header.Controls.Add(subtitle);
        header.Controls.Add(source);

        var body = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(32, 24, 32, 24),
            BackColor = Theme.Surface
        };

        var userLabel = Theme.Label("Usuario", Theme.BodyBold);
        userLabel.Location = new Point(32, 30);

        _user = new TextBox
        {
            Text = "admin",
            Location = new Point(32, 56),
            Width = 386,
            Font = new Font("Segoe UI", 11f)
        };

        var passLabel = Theme.Label("Contrasena", Theme.BodyBold);
        passLabel.Location = new Point(32, 104);

        _password = new TextBox
        {
            Location = new Point(32, 130),
            Width = 386,
            UseSystemPasswordChar = true,
            Font = new Font("Segoe UI", 11f)
        };

        _login = Theme.Primary("Entrar al sistema");
        _login.Location = new Point(32, 186);
        _login.Size = new Size(386, 44);
        _login.AutoSize = false;
        _login.Font = new Font("Segoe UI Semibold", 11f);
        _login.Click += OnLogin;

        _status = new Label
        {
            Location = new Point(32, 246),
            Width = 386,
            Height = 48,
            Font = Theme.Body,
            ForeColor = Theme.Danger
        };

        var hint = Theme.Label(
            "Usuarios de prueba:  admin / admin123   -   cajero / cajero123",
            Theme.Body,
            Theme.Muted);
        hint.Location = new Point(32, 320);

        body.Controls.Add(userLabel);
        body.Controls.Add(_user);
        body.Controls.Add(passLabel);
        body.Controls.Add(_password);
        body.Controls.Add(_login);
        body.Controls.Add(_status);
        body.Controls.Add(hint);

        Controls.Add(body);
        Controls.Add(header);

        AcceptButton = _login;
        Shown += (_, _) => _password.Focus();
    }

    private async void OnLogin(object? sender, EventArgs e)
    {
        var username = _user.Text.Trim();
        var password = _password.Text;

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            _status.Text = "Escribe el usuario y la contrasena.";
            return;
        }

        _login.Enabled = false;
        _status.ForeColor = Theme.Muted;
        _status.Text = "Conectando con el servidor...";

        var api = new ApiClient(Settings.ApiBaseUrl);

        try
        {
            var session = await api.LoginAsync(username, password);

            Hide();
            using var main = new MainForm(api, session);
            main.ShowDialog();
            Close();
        }
        catch (ApiException exception)
        {
            _status.ForeColor = Theme.Danger;
            _status.Text = exception.Message;
        }
        catch (HttpRequestException)
        {
            _status.ForeColor = Theme.Danger;
            _status.Text = $"No se pudo conectar con el servidor en {Settings.ApiBaseUrl}.";
        }
        finally
        {
            _login.Enabled = true;
        }
    }
}
