using System;

namespace WarehouseApp.Models
{
    public class InventoryItem
    {
        public long Num { get; set; }
        public string ProductName { get; set; }
        public string Sku { get; set; }
        public string CategoryName { get; set; }
        public string WarehouseName { get; set; }
        public int Quantity { get; set; }
        public int Reserved { get; set; }
        public int Available { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
    }
}