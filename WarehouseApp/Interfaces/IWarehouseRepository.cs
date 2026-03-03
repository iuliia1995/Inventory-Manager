using System.Collections.Generic;
using WarehouseApp.Models;

namespace WarehouseApp.Interfaces
{
    public interface IWarehouseRepository
    {
        void AddWarehouse(string code, string name, string address, int? maxCapacity = null);
        List<Warehouse> GetAllWarehouses();
        Warehouse GetWarehouseById(int id);
        void UpdateWarehouse(int id, string code, string name, string address, int? maxCapacity);
        void DeactivateWarehouse(int id);
        void DeleteWarehouse(int id);
    }
}