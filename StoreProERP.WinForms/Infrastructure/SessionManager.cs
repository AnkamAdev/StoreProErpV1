using StoreProERP.Services.Session;

namespace StoreProERP.Infrastructure.Session;

public static class SessionManager
{
    public static UserSession? Current { get; private set; }

    public static bool IsLoggedIn => Current != null;

    public static void Login(UserSession session)
    {
        Current = session;
    }

    public static void Logout()
    {
        Current = null;
    }
}