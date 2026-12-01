using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryFlow.Application.Common.Models
{
    public record LowStockAlert(Guid ProductId, string Sku, string ProductName,
    Guid WarehouseId, string WarehouseName,
    int QuantityOnHand, int ReorderThreshold);
    
}
