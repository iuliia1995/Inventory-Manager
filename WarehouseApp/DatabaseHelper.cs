using Npgsql;

namespace WarehouseApp
{
    public static class DatabaseHelper
    {
        private static readonly string ConnectionString =
            "Host=46.191.235.28;Port=5432;Database=iuliia_ai;Username=missantipina;Password=123456789u;SSL Mode=Disable;";

        public static NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(ConnectionString);
        }
    }
}