namespace PsbBankApp.Models
{
    public static class UserSession
    {
        public static string FullName = "Не выполнен вход";
        public static string RoleName = "администратор"; 

        public static bool IsAdmin => RoleName == "администратор";
    }
}
