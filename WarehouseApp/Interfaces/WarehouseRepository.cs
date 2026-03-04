using System;
using System.Collections.Generic;
using Npgsql;
using WarehouseApp.Models;

namespace WarehouseApp.Interfaces
{
    public class WarehouseRepository : IWarehouseRepository
    {
        public void AddWarehouse(string code, string name, string address, int? maxCapacity = null)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                using (var checkCmd = new NpgsqlCommand("SELECT COUNT(*) FROM warehouses WHERE code = @code", conn))
                {
                    checkCmd.Parameters.AddWithValue("@code", code);
                    long count = (long)checkCmd.ExecuteScalar();
                    if (count > 0)
                    {
                        Console.WriteLine($"Склад с кодом '{code}' уже существует");
                        return;
                    }
                }

                using (var cmd = new NpgsqlCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandText = @"INSERT INTO warehouses 
                        (code, name, address, is_active, max_capacity) 
                        VALUES (@code, @name, @address, true, @maxCapacity)";

                    cmd.Parameters.AddWithValue("@code", code);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@address", address ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@maxCapacity", maxCapacity ?? (object)DBNull.Value);

                    cmd.ExecuteNonQuery();
                    Console.WriteLine($"Склад '{name}' успешно добавлен!");
                }
            }
        }

        public List<Warehouse> GetAllWarehouses()
        {
            var warehouses = new List<Warehouse>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT id, code, name, address, is_active, max_capacity FROM warehouses", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        warehouses.Add(new Warehouse
                        {
                            Id = reader.GetInt32(0),
                            Code = reader.GetString(1),
                            Name = reader.GetString(2),
                            Address = reader.IsDBNull(3) ? null : reader.GetString(3),
                            IsActive = reader.GetBoolean(4),
                            MaxCapacity = reader.IsDBNull(5) ? (int?)null : reader.GetInt32(5)
                        });
                    }
                }
            }
            return warehouses;
        }

        public Warehouse GetWarehouseById(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT id, code, name, address, is_active, max_capacity FROM warehouses WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Warehouse
                            {
                                Id = reader.GetInt32(0),
                                Code = reader.GetString(1),
                                Name = reader.GetString(2),
                                Address = reader.IsDBNull(3) ? null : reader.GetString(3),
                                IsActive = reader.GetBoolean(4),
                                MaxCapacity = reader.IsDBNull(5) ? (int?)null : reader.GetInt32(5)
                            };
                        }
                    }
                }
            }
            return null;
        }

        public void UpdateWarehouse(int id, string code, string name, string address, int? maxCapacity)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandText = @"UPDATE warehouses 
                        SET code = @code, name = @name, address = @address, max_capacity = @maxCapacity 
                        WHERE id = @id";
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@code", code);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@address", address ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@maxCapacity", maxCapacity ?? (object)DBNull.Value);

                    int affected = cmd.ExecuteNonQuery();
                    if (affected > 0)
                        Console.WriteLine($"Склад с ID {id} обновлён");
                    else
                        Console.WriteLine($"Склад с ID {id} не найден");
                }
            }
        }

        public void DeactivateWarehouse(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("UPDATE warehouses SET is_active = false WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    int affected = cmd.ExecuteNonQuery();
                    if (affected > 0)
                        Console.WriteLine($"Склад ID {id} деактивирован");
                    else
                        Console.WriteLine($"Склад с ID {id} не найден");
                }
            }
        }

        public void DeleteWarehouse(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("DELETE FROM warehouses WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    int affected = cmd.ExecuteNonQuery();
                    if (affected > 0)
                        Console.WriteLine($"Склад с ID {id} удалён");
                    else
                        Console.WriteLine($"Склад с ID {id} не найден");
                }
            }
        }

        //public void DestroyAllData() нет, не тут
        //{
        //    using (var conn = DatabaseHelper.GetConnection())
        //    {
        //        conn.Open();
        //        using (var cmd = new NpgsqlCommand())
        //        {
        //            cmd.Connection = conn;
        //            cmd.CommandText = @"
        //                DELETE FROM stock_movements;
        //                DELETE FROM product_price_history;
        //                DELETE FROM warehouse_stocks;
        //                DELETE FROM products;
        //                DELETE FROM warehouses;
        //                DELETE FROM categories;";
        //            cmd.ExecuteNonQuery();
        //            Console.WriteLine("Все данные успешно удалены! ");
        //        }
        //    }
        //}
    }
}