using System;
using System.Collections.Generic;
using Npgsql;
using WarehouseApp.Models;

namespace WarehouseApp.Interfaces
{
    public class ProductRepository : IProductRepository
    {
        public void AddProduct(string sku, string name, string description, int? categoryId, decimal unitPrice, decimal? weight, string dimensions)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                // Проверка уникальности SKU
                using (var checkCmd = new NpgsqlCommand("SELECT COUNT(*) FROM products WHERE sku = @sku", conn))
                {
                    checkCmd.Parameters.AddWithValue("@sku", sku);
                    long count = (long)checkCmd.ExecuteScalar();
                    if (count > 0)
                    {
                        Console.WriteLine($"Товар с артикулом '{sku}' уже существует. Пропускаем.");
                        return;
                    }
                }

                using (var cmd = new NpgsqlCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandText = @"INSERT INTO products 
                        (sku, name, description, category_id, unit_price, weight, dimensions, is_active, created_at) 
                        VALUES (@sku, @name, @description, @categoryId, @unitPrice, @weight, @dimensions, true, @createdAt)";

                    cmd.Parameters.AddWithValue("@sku", sku);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@description", description ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@categoryId", categoryId ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@unitPrice", unitPrice);
                    cmd.Parameters.AddWithValue("@weight", weight ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@dimensions", dimensions ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@createdAt", DateTime.Now);

                    cmd.ExecuteNonQuery();
                    Console.WriteLine($"Товар '{name}' успешно добавлен.");
                }
            }
        }

        public void UpdateProductPrice(int productId, decimal newPrice)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                // Получаем старую цену для истории
                decimal oldPrice = 0;
                using (var selectCmd = new NpgsqlCommand("SELECT unit_price FROM products WHERE id = @id", conn))
                {
                    selectCmd.Parameters.AddWithValue("@id", productId);
                    var result = selectCmd.ExecuteScalar();
                    if (result == null)
                    {
                        Console.WriteLine($"Товар с ID {productId} не найден.");
                        return;
                    }
                    oldPrice = Convert.ToDecimal(result);
                }

                // Обновляем цену
                using (var updateCmd = new NpgsqlCommand("UPDATE products SET unit_price = @newPrice WHERE id = @id", conn))
                {
                    updateCmd.Parameters.AddWithValue("@id", productId);
                    updateCmd.Parameters.AddWithValue("@newPrice", newPrice);
                    updateCmd.ExecuteNonQuery();
                }

                // Записываем в историю
                using (var historyCmd = new NpgsqlCommand())
                {
                    historyCmd.Connection = conn;
                    historyCmd.CommandText = "INSERT INTO product_price_history (product_id, old_price, new_price) VALUES (@pid, @old, @new)";
                    historyCmd.Parameters.AddWithValue("@pid", productId);
                    historyCmd.Parameters.AddWithValue("@old", oldPrice);
                    historyCmd.Parameters.AddWithValue("@new", newPrice);
                    historyCmd.ExecuteNonQuery();
                }

                Console.WriteLine($"Цена товара ID {productId} изменена с {oldPrice} на {newPrice}.");
            }
        }

        public void DeactivateProduct(int productId)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("UPDATE products SET is_active = false WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", productId);
                    int affected = cmd.ExecuteNonQuery();
                    if (affected > 0)
                        Console.WriteLine($"Товар ID {productId} деактивирован.");
                    else
                        Console.WriteLine($"Товар с ID {productId} не найден.");
                }
            }
        }

        public List<Product> GetAllProducts()
        {
            var products = new List<Product>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT id, sku, name, description, category_id, unit_price, weight, dimensions, is_active, created_at FROM products", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        products.Add(new Product
                        {
                            Id = reader.GetInt32(0),
                            Sku = reader.GetString(1),
                            Name = reader.GetString(2),
                            Description = reader.IsDBNull(3) ? null : reader.GetString(3),
                            CategoryId = reader.IsDBNull(4) ? (int?)null : reader.GetInt32(4),
                            UnitPrice = reader.GetDecimal(5),
                            Weight = reader.IsDBNull(6) ? (decimal?)null : reader.GetDecimal(6),
                            Dimensions = reader.IsDBNull(7) ? null : reader.GetString(7),
                            IsActive = reader.GetBoolean(8),
                            CreatedAt = reader.GetDateTime(9)
                        });
                    }
                }
            }
            return products;
        }

        public Product GetProductById(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT id, sku, name, description, category_id, unit_price, weight, dimensions, is_active, created_at FROM products WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Product
                            {
                                Id = reader.GetInt32(0),
                                Sku = reader.GetString(1),
                                Name = reader.GetString(2),
                                Description = reader.IsDBNull(3) ? null : reader.GetString(3),
                                CategoryId = reader.IsDBNull(4) ? (int?)null : reader.GetInt32(4),
                                UnitPrice = reader.GetDecimal(5),
                                Weight = reader.IsDBNull(6) ? (decimal?)null : reader.GetDecimal(6),
                                Dimensions = reader.IsDBNull(7) ? null : reader.GetString(7),
                                IsActive = reader.GetBoolean(8),
                                CreatedAt = reader.GetDateTime(9)
                            };
                        }
                    }
                }
            }
            return null;
        }

        public List<InventoryItem> GetInventory()
        {
            var inventory = new List<InventoryItem>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(@"
            SELECT 
                ROW_NUMBER() OVER (ORDER BY p.name, w.code) as num,
                p.name as product_name,
                p.sku,
                c.name as category_name,
                w.name as warehouse_name,
                ws.quantity,
                ws.reserved_quantity,
                ws.quantity - ws.reserved_quantity as available,
                p.unit_price,
                ws.quantity * p.unit_price as total_price
            FROM warehouse_stocks ws
            JOIN products p ON ws.product_id = p.id
            LEFT JOIN categories c ON p.category_id = c.id
            JOIN warehouses w ON ws.warehouse_id = w.id
            WHERE p.is_active = true
            ORDER BY p.name, w.code", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        inventory.Add(new InventoryItem
                        {
                            Num = reader.GetInt64(0),
                            ProductName = reader.GetString(1),
                            Sku = reader.GetString(2),
                            CategoryName = reader.IsDBNull(3) ? null : reader.GetString(3),
                            WarehouseName = reader.GetString(4),
                            Quantity = reader.GetInt32(5),
                            Reserved = reader.GetInt32(6),
                            Available = reader.GetInt32(7),
                            UnitPrice = reader.GetDecimal(8),
                            TotalPrice = reader.GetDecimal(9)
                        });
                    }
                }
            }
            return inventory;
        }
    }
}