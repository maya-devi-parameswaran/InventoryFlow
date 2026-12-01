using InventoryFlow.Application.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryFlow.Application.Common.Interfaces
{
    public interface IStockNotifier
    {
        Task NotifyLowStockAsync(LowStockAlert alert, CancellationToken cancellationToken = default);
    }
}
