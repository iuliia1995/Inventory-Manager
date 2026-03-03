using System;
using System.Collections.Generic;
using WarehouseApp.Interfaces;
using WarehouseApp.Models;

namespace WarehouseApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Тестирование остатков...");

            try
            {
                var stockRepo = new WarehouseStockRepository();

                stockRepo.AddWarehouseStock(1, 3, 100);  
                stockRepo.AddWarehouseStock(2, 2, 50);   

                stockRepo.StockIn(1, 3, 20); // это будет приход
                 
                stockRepo.StockOut(1, 3, 30); // это будет расход

                var stocks = stockRepo.GetAllStocks();
                Console.WriteLine("\nОстатки на складах:");
                foreach (var s in stocks)
                {
                    Console.WriteLine($"Склад {s.WarehouseId}, Товар {s.ProductId}, Количество: {s.Quantity}, Резерв: {s.ReservedQuantity}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}