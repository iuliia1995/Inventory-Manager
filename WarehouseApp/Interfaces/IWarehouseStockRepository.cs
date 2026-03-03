using System.Collections.Generic;
using WarehouseApp.Models;

namespace WarehouseApp.Interfaces
{
    public interface IWarehouseStockRepository
    {
        void AddWarehouseStock(int warehouseId, int productId, int quantity, int reserved = 0);
        void StockIn(int warehouseId, int productId, int quantity);
        void StockOut(int warehouseId, int productId, int quantity);
        WarehouseStock GetStock(int warehouseId, int productId);
        List<WarehouseStock> GetAllStocks();
    }
}