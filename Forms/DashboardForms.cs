using System.Drawing;
using System.Windows.Forms;
using Lab09_Role_With_Session.Utils;

namespace Lab09_Role_With_Session.Forms
{
    public abstract class RoleDashboard : Form
    {
        protected RoleDashboard(string title, string welcomeText)
        {
            Text = title;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(520, 320);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10);

            Label heading = new Label
            {
                Text = welcomeText,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 55, 85),
                AutoSize = true,
                Location = new Point(45, 35)
            };
            Controls.Add(heading);

            Label sessionInfo = new Label
            {
                Text = "Session information:",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(48, 105)
            };
            Controls.Add(sessionInfo);

            Label userInfo = new Label
            {
                Text = "Name: " + (Session.CurrentUser == null ? "" : Session.CurrentUser.FullName) +
                       "\\nUsername: " + (Session.CurrentUser == null ? "" : Session.CurrentUser.Username) +
                       "\\nRole: " + (Session.CurrentUser == null ? "" : Session.CurrentUser.Role) +
                       "\\nUser ID: " + (Session.CurrentUser == null ? "" : Session.CurrentUser.UserId.ToString()),
                AutoSize = true,
                Location = new Point(48, 140)
            };
            Controls.Add(userInfo);

            Button btnLogout = new Button
            {
                Text = "Logout",
                Location = new Point(48, 235),
                Size = new Size(140, 40),
                BackColor = Color.FromArgb(180, 55, 55),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLogout.Click += delegate
            {
                Session.Logout();
                Close();
            };
            Controls.Add(btnLogout);
        }
    }

    public class SuperAdminDashboard : RoleDashboard
    {
        public SuperAdminDashboard() : base("Super Admin Dashboard", "Welcome, Super Admin!") { }
    }

    public class ShopOwnerDashboard : RoleDashboard
    {
        public ShopOwnerDashboard() : base("Shop Owner Dashboard", "Welcome, Shop Owner!") { }
    }

    public class CustomerDashboard : RoleDashboard
    {
        public CustomerDashboard() : base("Customer Dashboard", "Welcome, Customer!") { }
    }
}
