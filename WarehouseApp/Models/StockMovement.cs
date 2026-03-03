using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseApp.Models
{
    public class StockMovement
    {
        public int Id { get; set; }
        public int WarehouseId { get; set; }
        public int ProductId { get; set; }
        public string MovementType { get; set; } // IN или OUT
        public int Quantity { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
