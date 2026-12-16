
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Week3_Prototype
{
    public class RegisterForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;
        private Button btnCreate;
        private Label lblStatus;

        private readonly DatabaseHelper db = new DatabaseHelper();

        public RegisterForm()
        {
            Text = "Create Account";
            Size = new Size(420, 350);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            Label lblTitle = new Label
            {
                Text = "CREATE ACCOUNT",
                Font = new Font("Arial", 15, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(105, 25)
            };

            Label lblUser = new Label
            {
                Text = "Username:",
                Location = new Point(35, 85),
                AutoSize = true
            };

            txtUsername = new TextBox
            {
                Location = new Point(165, 82),
                Width = 200
            };

            Label lblPass = new Label
            {
                Text = "Password:",
                Location = new Point(35, 125),
                AutoSize = true
            };

            txtPassword = new TextBox
            {
                Location = new Point(165, 122),
                Width = 200,
                UseSystemPasswordChar = true
            };

            Label lblConfirm = new Label
            {
                Text = "Confirm Password:",
                Location = new Point(35, 165),
                AutoSize = true
            };

            txtConfirmPassword = new TextBox
            {
                Location = new Point(165, 162),
                Width = 200,
                UseSystemPasswordChar = true
            };

            btnCreate = new Button
            {
                Text = "Create Account",
                Location = new Point(165, 205),
                Width = 200,
                Height = 35
            };

            lblStatus = new Label
            {
                Text = "",
                ForeColor = Color.Red,
                Location = new Point(35, 255),
                AutoSize = true
            };

            btnCreate.Click += BtnCreate_Click;

            Controls.Add(lblTitle);
            Controls.Add(lblUser);
            Controls.Add(txtUsername);
            Controls.Add(lblPass);
            Controls.Add(txtPassword);
            Controls.Add(lblConfirm);
            Controls.Add(txtConfirmPassword);
            Controls.Add(btnCreate);
            Controls.Add(lblStatus);

            AcceptButton = btnCreate;
        }

        private void BtnCreate_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                lblStatus.Text = "Please complete all fields.";
                return;
            }

            if (username.Length > 50)
            {
                lblStatus.Text = "Username must be 50 characters or fewer.";
                return;
            }

            if (password.Length < 8)
            {
                lblStatus.Text = "Password must contain at least 8 characters.";
                return;
            }

            if (password != confirmPassword)
            {
                lblStatus.Text = "Passwords do not match.";
                return;
            }

            try
            {
                bool created = db.CreateUser(username, password);

                if (created)
                {
                    MessageBox.Show(
                        "Account created successfully. You can now log in.",
                        "Registration Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    lblStatus.Text = "That username is already taken.";
                }
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Unable to create the account. Please check your database connection.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
