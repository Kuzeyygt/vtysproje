using Npgsql;

namespace aedbc
{
    public static class DatabaseConnection
    {
        // Burayı kendi PostgreSQL bilgilerinizle değiştirin
        private static string connectionString = "Host=localhost;Port=5432;Username=postgres;Password=123;Database=uzay_istasyonu;";

        public static NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(connectionString);
        }

        public static void SetConnectionString(string connString)
        {
            connectionString = connString;
        }
    }
}
