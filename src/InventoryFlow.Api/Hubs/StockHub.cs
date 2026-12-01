using InventoryFlow.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace InventoryFlow.Api.Hubs
{
    [Authorize(Roles = $"{Roles.Admin},{Roles.WarehouseStaff}")]
    public class StockHub : Hub
    {
    }
}
