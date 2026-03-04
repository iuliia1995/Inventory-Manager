using System.Collections.Generic;
using WarehouseApp.Models;

namespace WarehouseApp.Interfaces
{
    public interface IStockMovementRepository
    {
        List<StockMovement> GetMovementsByProduct(int productId);
        List<StockMovement> GetMovementsByWarehouse(int warehouseId);
    }
}
