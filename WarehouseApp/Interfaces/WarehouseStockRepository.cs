using System;
using System.Collections.Generic;
using Npgsql;
using WarehouseApp.Models;

namespace WarehouseApp.Interfaces
{
    public class WarehouseStockRepository : IWarehouseStockRepository
    {
        public void AddWarehouseStock(int warehouseId, int productId, int quantity, int reserved = 0)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                // существует ли запись этого склада и товара
                using (var checkCmd = new NpgsqlCommand("SELECT COUNT(*) FROM warehouse_stocks WHERE warehouse_id = @wid AND product_id = @pid", conn))
                {
                    checkCmd.Parameters.AddWithValue("@wid", warehouseId);
                    checkCmd.Parameters.AddWithValue("@pid", productId);
                    long count = (long)checkCmd.ExecuteScalar();
                    if (count > 0)
                    {
                        Console.WriteLine($"Запись для склада {warehouseId} и товара {productId} уже существует...");
                        return;
                    }
                }

                using (var cmd = new NpgsqlCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandText = @"INSERT INTO warehouse_stocks 
                        (warehouse_id, product_id, quantity, reserved_quantity, last_restocked) 
                        VALUES (@wid, @pid, @quantity, @reserved, @lastRestocked)";
                    cmd.Parameters.AddWithValue("@wid", warehouseId);
                    cmd.Parameters.AddWithValue("@pid", productId);
                    cmd.Parameters.AddWithValue("@quantity", quantity);
                    cmd.Parameters.AddWithValue("@reserved", reserved);
                    cmd.Parameters.AddWithValue("@lastRestocked", DateTime.Now);
                    cmd.ExecuteNonQuery();
                    Console.WriteLine($"Начальный остаток для склада {warehouseId} и товара {productId} - {quantity}");
                }
            }
        }

        public void StockIn(int warehouseId, int productId, int quantity)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        using (var updateCmd = new NpgsqlCommand())
                        {
                            updateCmd.Connection = conn;
                            updateCmd.Transaction = transaction;
                            updateCmd.CommandText = @"UPDATE warehouse_stocks 
                                SET quantity = quantity + @qty, last_restocked = @now 
                                WHERE warehouse_id = @wid AND product_id = @pid";
                            updateCmd.Parameters.AddWithValue("@wid", warehouseId);
                            updateCmd.Parameters.AddWithValue("@pid", productId);
                            updateCmd.Parameters.AddWithValue("@qty", quantity);
                            updateCmd.Parameters.AddWithValue("@now", DateTime.Now);
                            int affected = updateCmd.ExecuteNonQuery();
                            if (affected == 0)
                            {
                                // если записи нет, создаём новую
                                using (var insertCmd = new NpgsqlCommand())
                                {
                                    insertCmd.Connection = conn;
                                    insertCmd.Transaction = transaction;
                                    insertCmd.CommandText = @"INSERT INTO warehouse_stocks 
                                        (warehouse_id, product_id, quantity, last_restocked) 
                                        VALUES (@wid, @pid, @qty, @now)";
                                    insertCmd.Parameters.AddWithValue("@wid", warehouseId);
                                    insertCmd.Parameters.AddWithValue("@pid", productId);
                                    insertCmd.Parameters.AddWithValue("@qty", quantity);
                                    insertCmd.Parameters.AddWithValue("@now", DateTime.Now);
                                    insertCmd.ExecuteNonQuery();
                                }
                            }
                        }

                        using (var moveCmd = new NpgsqlCommand())
                        {
                            moveCmd.Connection = conn;
                            moveCmd.Transaction = transaction;
                            moveCmd.CommandText = @"INSERT INTO stock_movements 
                                (warehouse_id, product_id, movement_type, quantity) 
                                VALUES (@wid, @pid, 'IN', @qty)";
                            moveCmd.Parameters.AddWithValue("@wid", warehouseId);
                            moveCmd.Parameters.AddWithValue("@pid", productId);
                            moveCmd.Parameters.AddWithValue("@qty", quantity);
                            moveCmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        Console.WriteLine($"Приход - {quantity} ед. товара {productId} на склад {warehouseId}");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Console.WriteLine($"Ошибка при выполнении прихода - {ex.Message}");
                    }
                }
            }
        }

        public void StockOut(int warehouseId, int productId, int quantity)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                int currentQty = 0;
                using (var checkCmd = new NpgsqlCommand("SELECT quantity FROM warehouse_stocks WHERE warehouse_id = @wid AND product_id = @pid", conn))
                {
                    checkCmd.Parameters.AddWithValue("@wid", warehouseId);
                    checkCmd.Parameters.AddWithValue("@pid", productId);
                    var result = checkCmd.ExecuteScalar();
                    if (result == null)
                    {
                        Console.WriteLine($"Ошибка! товар {productId} отсутствует на складе {warehouseId}");
                        return;
                    }
                    currentQty = Convert.ToInt32(result);
                }

                if (currentQty < quantity)
                {
                    Console.WriteLine($"Ошибка! недостаточно товара на складе. Доступно - {currentQty}, требуется - {quantity}");
                    return;
                }

                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        using (var updateCmd = new NpgsqlCommand())
                        {
                            updateCmd.Connection = conn;
                            updateCmd.Transaction = transaction;
                            updateCmd.CommandText = @"UPDATE warehouse_stocks 
                                SET quantity = quantity - @qty 
                                WHERE warehouse_id = @wid AND product_id = @pid";
                            updateCmd.Parameters.AddWithValue("@wid", warehouseId);
                            updateCmd.Parameters.AddWithValue("@pid", productId);
                            updateCmd.Parameters.AddWithValue("@qty", quantity);
                            updateCmd.ExecuteNonQuery();
                        }

                        using (var moveCmd = new NpgsqlCommand())
                        {
                            moveCmd.Connection = conn;
                            moveCmd.Transaction = transaction;
                            moveCmd.CommandText = @"INSERT INTO stock_movements 
                                (warehouse_id, product_id, movement_type, quantity) 
                                VALUES (@wid, @pid, 'OUT', @qty)";
                            moveCmd.Parameters.AddWithValue("@wid", warehouseId);
                            moveCmd.Parameters.AddWithValue("@pid", productId);
                            moveCmd.Parameters.AddWithValue("@qty", quantity);
                            moveCmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        Console.WriteLine($"Расход - {quantity} ед. товара {productId} со склада {warehouseId}");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Console.WriteLine($"Ошибка при выполнении расхода! {ex.Message}");
                    }
                }
            }
        }

        public WarehouseStock GetStock(int warehouseId, int productId)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT id, warehouse_id, product_id, quantity, reserved_quantity, last_restocked FROM warehouse_stocks WHERE warehouse_id = @wid AND product_id = @pid", conn))
                {
                    cmd.Parameters.AddWithValue("@wid", warehouseId);
                    cmd.Parameters.AddWithValue("@pid", productId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new WarehouseStock
                            {
                                Id = reader.GetInt32(0),
                                WarehouseId = reader.GetInt32(1),
                                ProductId = reader.GetInt32(2),
                                Quantity = reader.GetInt32(3),
                                ReservedQuantity = reader.GetInt32(4),
                                LastRestocked = reader.IsDBNull(5) ? (DateTime?)null : reader.GetDateTime(5)
                            };
                        }
                    }
                }
            }
            return null;
        }

        public List<WarehouseStock> GetAllStocks()
        {
            var stocks = new List<WarehouseStock>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT id, warehouse_id, product_id, quantity, reserved_quantity, last_restocked FROM warehouse_stocks", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        stocks.Add(new WarehouseStock
                        {
                            Id = reader.GetInt32(0),
                            WarehouseId = reader.GetInt32(1),
                            ProductId = reader.GetInt32(2),
                            Quantity = reader.GetInt32(3),
                            ReservedQuantity = reader.GetInt32(4),
                            LastRestocked = reader.IsDBNull(5) ? (DateTime?)null : reader.GetDateTime(5)
                        });
                    }
                }
            }
            return stocks;
        }
    }
}
