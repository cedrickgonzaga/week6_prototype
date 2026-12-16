
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Week3_Prototype
{
    public class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnRegister;
        private Label lblStatus;

        private readonly DatabaseHelper db = new DatabaseHelper();

        public string LoggedInUsername { get; private set; } = "";

        public LoginForm()
        {
            Text = "Student Queue Manager - Login";
            Size = new Size(400, 330);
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
                Location = new Point(140, 175),
                Width = 200,
                Height = 35
            };

            btnRegister = new Button
            {
                Text = "Create Account",
                Location = new Point(140, 215),
                Width = 200,
                Height = 30
            };

            lblStatus = new Label
            {
                Text = "",
                ForeColor = Color.Red,
                Location = new Point(45, 260),
                AutoSize = true
            };

            btnLogin.Click += BtnLogin_Click;
            btnRegister.Click += BtnRegister_Click;

            Controls.Add(lblTitle);
            Controls.Add(lblUser);
            Controls.Add(txtUsername);
            Controls.Add(lblPass);
            Controls.Add(txtPassword);
            Controls.Add(btnLogin);
            Controls.Add(btnRegister);
            Controls.Add(lblStatus);

            AcceptButton = btnLogin;

            AppLogger.Log("INFO", "Login screen opened.");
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

            try
            {
                if (db.ValidateUser(username, password))
                {
                    LoggedInUsername = username;

                    AppLogger.Log(
                        "INFO",
                        "Successful login for username: " + username
                    );

                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    AppLogger.Log(
                        "ERROR",
                        "Failed login attempt for username: " + username
                    );

                    lblStatus.Text = "Invalid username or password.";

                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                AppLogger.Log(
                    "ERROR",
                    "Login database error for username: " +
                    username + ". Details: " + ex.Message
                );

                MessageBox.Show(
                    "Unable to connect to the database. Please try again.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void BtnRegister_Click(object? sender, EventArgs e)
        {
            using (RegisterForm registerForm = new RegisterForm())
            {
                registerForm.ShowDialog();
            }

            lblStatus.Text = "You can now log in with your account.";
        }
    }
}
