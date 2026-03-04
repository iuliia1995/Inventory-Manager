using System;
using Npgsql;

namespace WarehouseApp.Interfaces
{
    public class DatabaseMaintenanceRepository : IDatabaseMaintenanceRepository
    {
        public void DestroyAllData()
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandText = @"
                        DELETE FROM stock_movements;
                        DELETE FROM product_price_history;
                        DELETE FROM warehouse_stocks;
                        DELETE FROM products;
                        DELETE FROM warehouses;
                        DELETE FROM categories;";
                    cmd.ExecuteNonQuery();
                }
            }
            Console.WriteLine("Все данные успешно удалены.");
        }
    }
}