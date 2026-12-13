using Microsoft.Data.SqlClient;

namespace HotelManager.Core.Data
{
    public static class Database
    {
        private static string connectionString =
            "Server=localhost;" +
            "Database=HotelManagementDB;" +
            "Integrated Security=True;" +
            "TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}