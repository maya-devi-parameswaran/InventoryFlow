using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryFlow.Domain.Events
{
    public record LowStockEvent(Guid ProductId, Guid WarehouseId, int QuantityOnHand, int ReorderThreshold);
    
}
