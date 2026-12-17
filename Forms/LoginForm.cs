using System;
using System.Drawing;
using System.Windows.Forms;
using Lab09_Role_With_Session.Models;
using Lab09_Role_With_Session.Utils;

namespace Lab09_Role_With_Session.Forms
{
    public class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Label lblMessage;
        private Button btnLogin;

        public LoginForm()
        {
            Text = "Lab 09 - Role with Session | Login";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(440, 390);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10);

            Label heading = new Label
            {
                Text = "ROLE-BASED LOGIN",
                Font = new Font("Segoe UI", 19, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 55, 85),
                AutoSize = true,
                Location = new Point(83, 30)
            };
            Controls.Add(heading);

            Label subtitle = new Label
            {
                Text = "OOP2 Lab 09 • Role with Session",
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(105, 72)
            };
            Controls.Add(subtitle);

            Controls.Add(MakeLabel("Username", 55, 120));
            txtUsername = new TextBox
            {
                Name = "txtUsername",
                Location = new Point(55, 148),
                Size = new Size(330, 30)
            };
            Controls.Add(txtUsername);

            Controls.Add(MakeLabel("Password", 55, 190));
            txtPassword = new TextBox
            {
                Name = "txtPassword",
                Location = new Point(55, 218),
                Size = new Size(330, 30),
                UseSystemPasswordChar = true
            };
            Controls.Add(txtPassword);

            btnLogin = new Button
            {
                Name = "btnLogin",
                Text = "Login",
                Location = new Point(55, 265),
                Size = new Size(330, 40),
                BackColor = Color.FromArgb(45, 95, 165),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLogin.Click += btnLogin_Click;
            Controls.Add(btnLogin);

            lblMessage = new Label
            {
                Name = "lblMessage",
                Location = new Point(55, 312),
                Size = new Size(330, 28),
                ForeColor = Color.Firebrick,
                TextAlign = ContentAlignment.MiddleCenter
            };
            Controls.Add(lblMessage);

            Label demo = new Label
            {
                Text = "Demo: admin / 123   |   owner / 123   |   customer / 123",
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.DimGray,
                AutoSize = true,
                Location = new Point(45, 350)
            };
            Controls.Add(demo);

            AcceptButton = btnLogin;
        }

        private Label MakeLabel(string text, int x, int y)
        {
            return new Label { Text = text, AutoSize = true, Location = new Point(x, y) };
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            User user = null;

            // Sample users for demonstrating Role and Session only.
            if (username == "admin" && password == "123")
                user = new SuperAdmin(1, "Super Admin", username);
            else if (username == "owner" && password == "123")
                user = new ShopOwner(2, "Shop Owner", username);
            else if (username == "customer" && password == "123")
                user = new Customer(3, "Customer User", username);

            if (user == null)
            {
                lblMessage.Text = "Invalid username or password.";
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            Session.Login(user);
            Form dashboard = Session.CurrentUser.CreateDashboard();
            dashboard.FormClosed += Dashboard_FormClosed;
            dashboard.Show();
            Hide();
        }

        private void Dashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            Session.Logout();
            txtUsername.Clear();
            txtPassword.Clear();
            lblMessage.Text = "";
            Show();
            txtUsername.Focus();
        }
    }
}
