using System.Collections.Generic;
using WarehouseApp.Models;

namespace WarehouseApp.Interfaces
{
    public interface IProductRepository
    {
        void AddProduct(string sku, string name, string description, int? categoryId, decimal unitPrice, decimal? weight, string dimensions);
        void UpdateProductPrice(int productId, decimal newPrice);
        void DeactivateProduct(int productId);
        List<Product> GetAllProducts();
        Product GetProductById(int id);
        List<InventoryItem> GetInventory();
    }
}