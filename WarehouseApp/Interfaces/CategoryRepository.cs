using System;
using System.Collections.Generic;
using Npgsql;
using WarehouseApp.Models;

namespace WarehouseApp.Interfaces
{
    public class CategoryRepository : ICategoryRepository
    {
        public void AddCategory(string name, int? parentId = null)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                using (var checkCmd = new NpgsqlCommand("SELECT COUNT(*) FROM categories WHERE name = @name", conn))
                {
                    checkCmd.Parameters.AddWithValue("@name", name);
                    long count = (long)checkCmd.ExecuteScalar();
                    if (count > 0)
                    {
                        Console.WriteLine($"Категория '{name}' уже существует");
                        return;
                    }
                }

                using (var cmd = new NpgsqlCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandText = "INSERT INTO categories (name, parent_id) VALUES (@name, @parentId)";
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@parentId", (object)parentId ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                    Console.WriteLine($"Категория '{name}' успешно добавлена.");
                }
            }
        }

        public List<Category> GetAllCategories()
        {
            var categories = new List<Category>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT id, name, parent_id FROM categories", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        categories.Add(new Category
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            ParentId = reader.IsDBNull(2) ? (int?)null : reader.GetInt32(2)
                        });
                    }
                }
            }
            return categories;
        }

        public Category GetCategoryById(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT id, name, parent_id FROM categories WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Category
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                ParentId = reader.IsDBNull(2) ? (int?)null : reader.GetInt32(2)
                            };
                        }
                    }
                }
            }
            return null;
        }

        public void UpdateCategory(int id, string name, int? parentId)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandText = "UPDATE categories SET name = @name, parent_id = @parentId WHERE id = @id";
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@parentId", (object)parentId ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
            Console.WriteLine($"Категория с ID {id} обновлена");
        }

        public void DeleteCategory(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("DELETE FROM categories WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
            Console.WriteLine($"Категория с ID {id} удалена");
        }
    }
}