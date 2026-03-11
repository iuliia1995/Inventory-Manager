//using System;
//using System.Collections.Generic;
//using WarehouseApp.Interfaces;
//using WarehouseApp.Models;

//namespace WarehouseApp
//{
//    class Program
//    {
//        static void Main(string[] args)
//        {
//            var categoryRepo = new CategoryRepository();
//            var productRepo = new ProductRepository();
//            var warehouseRepo = new WarehouseRepository();
//            var stockRepo = new WarehouseStockRepository();
//            var maintenanceRepo = new DatabaseMaintenanceRepository();

//            while (true)
//            {
//                Console.Clear();
//                Console.WriteLine("=======================================");
//                Console.WriteLine("|    СИСТЕМА УПРАВЛЕНИЯ СКЛАДОМ       |");
//                Console.WriteLine("=======================================");
//                Console.WriteLine("1.  Добавить категорию");
//                Console.WriteLine("2.  Добавить товар");
//                Console.WriteLine("3.  Добавить склад");
//                Console.WriteLine("4.  Установить начальный остаток");
//                Console.WriteLine("5.  Приход товара");
//                Console.WriteLine("6.  Расход товара");
//                Console.WriteLine("7.  Изменить цену товара");
//                Console.WriteLine("8.  Деактивировать товар");
//                Console.WriteLine("9.  Деактивировать склад");
//                Console.WriteLine("10. Показать инвентаризацию");
//                Console.WriteLine("11. Информация о складе по ID");
//                Console.WriteLine("12. Удалить все данные");
//                Console.WriteLine("0.  Выход");
//                Console.Write("Выберите действие: ");

//                string choice = Console.ReadLine();

//                try
//                {
//                    switch (choice)
//                    {
//                        case "1": AddCategory(categoryRepo); break;
//                        case "2": AddProduct(productRepo); break;
//                        case "3": AddWarehouse(warehouseRepo); break;
//                        case "4": AddWarehouseStock(stockRepo); break;
//                        case "5": StockIn(stockRepo); break;
//                        case "6": StockOut(stockRepo); break;
//                        case "7": UpdatePrice(productRepo); break;
//                        case "8": DeactivateProduct(productRepo); break;
//                        case "9": DeactivateWarehouse(warehouseRepo); break;
//                        case "10": ShowInventory(productRepo); break;
//                        case "11": ShowWarehouseById(warehouseRepo); break;
//                        case "12": DestroyAllData(maintenanceRepo); break;
//                        case "0":
//                            Console.WriteLine("До свидания!");
//                            return;
//                        default:
//                            Console.WriteLine(" Неверный выбор. Попробуйте снова.");
//                            break;
//                    }
//                }
//                catch (Exception ex)
//                {
//                    Console.WriteLine($" Ошибка: {ex.Message}");
//                }

//                Console.WriteLine("\nНажмите любую клавишу, чтобы продолжить...");
//                Console.ReadKey();
//            }
//        }


//        static void AddCategory(ICategoryRepository repo)
//        {
//            Console.Write("Введите название категории: ");
//            string name = Console.ReadLine();
//            Console.Write("Введите ID родительской категории (или оставьте пустым): ");
//            string parentInput = Console.ReadLine();
//            int? parentId = null;
//            if (!string.IsNullOrWhiteSpace(parentInput))
//            {
//                parentId = int.Parse(parentInput);
//            }
//            repo.AddCategory(name, parentId);
//        }

//        static void AddProduct(IProductRepository repo)
//        {
//            Console.Write("Введите артикул: ");
//            string sku = Console.ReadLine();
//            Console.Write("Введите наименование: ");
//            string name = Console.ReadLine();
//            Console.Write("Введите описание: ");
//            string desc = Console.ReadLine();
//            Console.Write("Введите ID категории: ");
//            int catId = int.Parse(Console.ReadLine());
//            Console.Write("Введите цену: ");
//            decimal price = decimal.Parse(Console.ReadLine());
//            Console.Write("Введите вес (необязательно): ");
//            string weightInput = Console.ReadLine();
//            decimal? weight = null;
//            if (!string.IsNullOrWhiteSpace(weightInput))
//            {
//                weight = decimal.Parse(weightInput);
//            }
//            Console.Write("Введите габариты (необязательно): ");
//            string dimensions = Console.ReadLine();
//            repo.AddProduct(sku, name, desc, catId, price, weight, dimensions);
//        }

//        static void AddWarehouse(IWarehouseRepository repo)
//        {
//            Console.Write("Введите код склада: ");
//            string code = Console.ReadLine();
//            Console.Write("Введите название склада: ");
//            string name = Console.ReadLine();
//            Console.Write("Введите адрес: ");
//            string address = Console.ReadLine();
//            Console.Write("Введите максимальную вместимость (необязательно): ");
//            string capacityInput = Console.ReadLine();
//            int? capacity = null;
//            if (!string.IsNullOrWhiteSpace(capacityInput))
//            {
//                capacity = int.Parse(capacityInput);
//            }
//            repo.AddWarehouse(code, name, address, capacity);
//        }

//        static void AddWarehouseStock(IWarehouseStockRepository repo)
//        {
//            Console.Write("Введите ID склада: ");
//            int wid = int.Parse(Console.ReadLine());
//            Console.Write("Введите ID товара: ");
//            int pid = int.Parse(Console.ReadLine());
//            Console.Write("Введите количество: ");
//            int qty = int.Parse(Console.ReadLine());
//            Console.Write("Введите резерв (0 по умолчанию): ");
//            string reservedInput = Console.ReadLine();
//            int reserved = 0;
//            if (!string.IsNullOrWhiteSpace(reservedInput))
//            {
//                reserved = int.Parse(reservedInput);
//            }
//            repo.AddWarehouseStock(wid, pid, qty, reserved);
//        }

//        static void StockIn(IWarehouseStockRepository repo)
//        {
//            Console.Write("Введите ID склада: ");
//            int wid = int.Parse(Console.ReadLine());
//            Console.Write("Введите ID товара: ");
//            int pid = int.Parse(Console.ReadLine());
//            Console.Write("Введите количество: ");
//            int qty = int.Parse(Console.ReadLine());
//            repo.StockIn(wid, pid, qty);
//        }

//        static void StockOut(IWarehouseStockRepository repo)
//        {
//            Console.Write("Введите ID склада: ");
//            int wid = int.Parse(Console.ReadLine());
//            Console.Write("Введите ID товара: ");
//            int pid = int.Parse(Console.ReadLine());
//            Console.Write("Введите количество: ");
//            int qty = int.Parse(Console.ReadLine());
//            repo.StockOut(wid, pid, qty);
//        }

//        static void UpdatePrice(IProductRepository repo)
//        {
//            Console.Write("Введите ID товара: ");
//            int pid = int.Parse(Console.ReadLine());
//            Console.Write("Введите новую цену: ");
//            decimal price = decimal.Parse(Console.ReadLine());
//            repo.UpdateProductPrice(pid, price);
//        }

//        static void DeactivateProduct(IProductRepository repo)
//        {
//            Console.Write("Введите ID товара: ");
//            int pid = int.Parse(Console.ReadLine());
//            repo.DeactivateProduct(pid);
//        }

//        static void DeactivateWarehouse(IWarehouseRepository repo)
//        {
//            Console.Write("Введите ID склада: ");
//            int wid = int.Parse(Console.ReadLine());
//            repo.DeactivateWarehouse(wid);
//        }

//        static void ShowInventory(IProductRepository repo)
//        {
//            var inventory = repo.GetInventory();
//            if (inventory.Count == 0)
//            {
//                Console.WriteLine("Инвентаризация пуста.");
//                return;
//            }
//            Console.WriteLine("\n{0,-5} {1,-20} {2,-10} {3,-15} {4,-15} {5,-8} {6,-8} {7,-8} {8,-10} {9,-12}",
//                "№", "Товар", "SKU", "Категория", "Склад", "Кол-во", "Резерв", "Доступно", "Цена", "Стоимость");
//            foreach (var item in inventory)
//            {
//                Console.WriteLine($"{item.Num,-5} {item.ProductName,-20} {item.Sku,-10} {item.CategoryName,-15} {item.WarehouseName,-15} {item.Quantity,-8} {item.Reserved,-8} {item.Available,-8} {item.UnitPrice,-10} {item.TotalPrice,-12}");
//            }
//        }

//        static void ShowWarehouseById(IWarehouseRepository repo)
//        {
//            Console.Write("Введите ID склада: ");
//            int wid = int.Parse(Console.ReadLine());
//            var wh = repo.GetWarehouseById(wid);
//            if (wh == null)
//                Console.WriteLine("Склад не найден.");
//            else
//            {
//                Console.WriteLine($"ID: {wh.Id}, Код: {wh.Code}, Название: {wh.Name}, Адрес: {wh.Address}, Активен: {wh.IsActive}, Вместимость: {wh.MaxCapacity}");
//            }
//        }

//        static void DestroyAllData(IDatabaseMaintenanceRepository repo)
//        {
//            Console.Write("Вы уверены? Это удалит ВСЕ данные! (y/n): ");
//            if (Console.ReadLine().ToLower() == "y")
//                repo.DestroyAllData();
//        }
//    }
//}

//---------------------------------------------------------------------------------------------------------------------------------

using System;
using Npgsql;

namespace TestTransaction
{
    class Program
    {
        static string connString = "Host=46.191.235.28;Port=5432;Database=iuliia_ai;Username=missantipina;Password=123456789u;SSL Mode=Disable;";

        static void Main()
        {
            Console.WriteLine("Проверка подключения и транзакции");

            EnsureStudentTable();

            Console.WriteLine("\nДо транзакции");
            ShowStudents();

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // INSERT
                        using (var cmd = new NpgsqlCommand("INSERT INTO student (name, age) VALUES (@name, @age)", conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@name", "Иван Петров");
                            cmd.Parameters.AddWithValue("@age", 20);
                            cmd.ExecuteNonQuery();
                            Console.WriteLine("INSERT выполнен.");
                        }

                        // UPDATE
                        using (var cmd = new NpgsqlCommand("UPDATE student SET age = age + 1 WHERE name = @name", conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@name", "Юлия Фанисовна");
                            int rows = cmd.ExecuteNonQuery();
                            Console.WriteLine($"UPDATE выполнен, обновлено строк {rows}.");
                        }

                        // DELETE
                        using (var cmd = new NpgsqlCommand("DELETE FROM student WHERE age > 100", conn, transaction))
                        {
                            int rows = cmd.ExecuteNonQuery();
                            Console.WriteLine($"DELETE выполнен, удалено строк {rows}.");
                        }

                        transaction.Commit();
                        Console.WriteLine("Транзакция зафиксирована.");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Console.WriteLine($"Ошибка {ex.Message}");
                        Console.WriteLine("Транзакция откачена.");
                    }
                }
            }

            Console.WriteLine("\nПосле транзакции");
            ShowStudents();

            Console.WriteLine("\nНажми любую клавишу для выхода.");
            Console.ReadKey();
        }

        static void EnsureStudentTable()
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(@"
                    CREATE TABLE IF NOT EXISTS student (
                        id SERIAL PRIMARY KEY,
                        name TEXT,
                        age INT
                    );", conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        static void ShowStudents()
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT id, name, age FROM student ORDER BY id", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.HasRows)
                    {
                        Console.WriteLine("Таблица student пуста.");
                        return;
                    }
                    while (reader.Read())
                    {
                        Console.WriteLine($"ID: {reader.GetInt32(0)}, Имя: {reader.GetString(1)}, Возраст: {reader.GetInt32(2)}");
                    }
                }
            }
        }
    }
}