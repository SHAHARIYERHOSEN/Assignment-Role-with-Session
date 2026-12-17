using System.Windows.Forms;
using Lab09_Role_With_Session.Forms;

namespace Lab09_Role_With_Session.Models
{
    // Abstract parent class: all application users share common properties.
    public abstract class User
    {
        public int UserId { get; private set; }
        public string FullName { get; private set; }
        public string Username { get; private set; }
        public abstract string Role { get; }

        protected User(int id, string fullName, string username)
        {
            UserId = id;
            FullName = fullName;
            Username = username;
        }

        // Polymorphism: each role returns its own dashboard form.
        public abstract Form CreateDashboard();
    }

    public class SuperAdmin : User
    {
        public SuperAdmin(int id, string fullName, string username)
            : base(id, fullName, username) { }

        public override string Role { get { return "SuperAdmin"; } }

        public override Form CreateDashboard()
        {
            return new SuperAdminDashboard();
        }
    }

    public class ShopOwner : User
    {
        public ShopOwner(int id, string fullName, string username)
            : base(id, fullName, username) { }

        public override string Role { get { return "ShopOwner"; } }

        public override Form CreateDashboard()
        {
            return new ShopOwnerDashboard();
        }
    }

    public class Customer : User
    {
        public Customer(int id, string fullName, string username)
            : base(id, fullName, username) { }

        public override string Role { get { return "Customer"; } }

        public override Form CreateDashboard()
        {
            return new CustomerDashboard();
        }
    }
}
