namespace StoreIntakeApp.Forms;

public class LoginForm : Form
{
    private readonly TextBox _txtUsername = new();
    private readonly TextBox _txtPassword = new();
    private readonly Label _lblError = new();

    public LoginForm()
    {
        Text = "Login";
        Width = 360;
        Height = 220;
        StartPosition = FormStartPosition.CenterScreen;

        var lblUsername = new Label { Text = "Username", Left = 20, Top = 20, Width = 80 };
        _txtUsername.Left = 120;
        _txtUsername.Top = 18;
        _txtUsername.Width = 200;

        var lblPassword = new Label { Text = "Password", Left = 20, Top = 60, Width = 80 };
        _txtPassword.Left = 120;
        _txtPassword.Top = 58;
        _txtPassword.Width = 200;
        _txtPassword.PasswordChar = '*';

        var btnLogin = new Button { Text = "Login", Left = 120, Top = 95, Width = 90 };
        var btnCancel = new Button { Text = "Cancel", Left = 230, Top = 95, Width = 90 };

        _lblError.Left = 20;
        _lblError.Top = 130;
        _lblError.Width = 300;
        _lblError.ForeColor = Color.Red;

        btnLogin.Click += (_, _) => AttemptLogin();
        btnCancel.Click += (_, _) => Close();

        Controls.AddRange([lblUsername, _txtUsername, lblPassword, _txtPassword, btnLogin, btnCancel, _lblError]);
    }

    private void AttemptLogin()
    {
        var username = _txtUsername.Text.Trim();
        var password = _txtPassword.Text;

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            _lblError.Text = "Please enter username and password.";
            return;
        }

        if (username == "admin")
        {
            DialogResult = DialogResult.OK;
            Close();
            return;
        }

        _lblError.Text = "Invalid credentials.";
    }
}

