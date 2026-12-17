using System;
using System.Windows.Forms;
using Lab09_Role_With_Session.Forms;

namespace Lab09_Role_With_Session
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }
}
