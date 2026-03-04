using System.Collections.Generic;
using WarehouseApp.Models;

namespace WarehouseApp.Interfaces
{
    public interface IProductPriceHistoryRepository
    {
        List<ProductPriceHistory> GetHistoryByProduct(int productId);
    }
}