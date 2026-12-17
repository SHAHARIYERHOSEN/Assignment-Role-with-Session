using Lab09_Role_With_Session.Models;

namespace Lab09_Role_With_Session.Utils
{
    // Stores the logged-in user while the application is running.
    public static class Session
    {
        public static User CurrentUser { get; private set; }

        public static bool IsLoggedIn
        {
            get { return CurrentUser != null; }
        }

        public static void Login(User user)
        {
            CurrentUser = user;
        }

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}
