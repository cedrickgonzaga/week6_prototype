
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Week3_Prototype;

public class LoginForm : Form
{
    private TextBox txtUsername;
    private TextBox txtPassword;
    private Button btnLogin;
    private Label lblStatus;

    public string LoggedInUsername { get; private set; } = "";

    public LoginForm()
    {
        Text = "Student Queue Manager - Login";
        Size = new Size(400, 300);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        Label lblTitle = new Label
        {
            Text = "STUDENT QUEUE MANAGER",
            Font = new Font("Arial", 15, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(55, 30)
        };

        Label lblUser = new Label
        {
            Text = "Username:",
            Location = new Point(45, 95),
            AutoSize = true
        };

        txtUsername = new TextBox
        {
            Location = new Point(140, 92),
            Width = 200
        };

        Label lblPass = new Label
        {
            Text = "Password:",
            Location = new Point(45, 135),
            AutoSize = true
        };

        txtPassword = new TextBox
        {
            Location = new Point(140, 132),
            Width = 200,
            UseSystemPasswordChar = true
        };

        btnLogin = new Button
        {
            Text = "Login",
            Location = new Point(140, 180),
            Width = 200,
            Height = 35
        };

        lblStatus = new Label
        {
            Text = "",
            ForeColor = Color.Red,
            Location = new Point(45, 225),
            AutoSize = true
        };

        btnLogin.Click += BtnLogin_Click;

        Controls.Add(lblTitle);
        Controls.Add(lblUser);
        Controls.Add(txtUsername);
        Controls.Add(lblPass);
        Controls.Add(txtPassword);
        Controls.Add(btnLogin);
        Controls.Add(lblStatus);

        AcceptButton = btnLogin;
    }

    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        string username = txtUsername.Text.Trim();
        string password = txtPassword.Text;

        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            lblStatus.Text = "Please enter username and password.";
            return;
        }

        // TEMPORARY: Replace with database authentication
        // using salted PBKDF2 in Part B, Step 4.

        LoggedInUsername = username;

        DialogResult = DialogResult.OK;
        Close();
    }
}
