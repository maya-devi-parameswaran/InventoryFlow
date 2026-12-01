using InventoryFlow.Application.Common.Interfaces;
using InventoryFlow.Application.Common.Models;
using Microsoft.AspNetCore.SignalR;

namespace InventoryFlow.Api.Services
{
    public class SignalRStockNotifier : IStockNotifier
    {
        private readonly IHubContext<Hub> _hub;

        public SignalRStockNotifier(IHubContext<Hub> hub)
        {
            _hub = hub;
        }

        public Task NotifyLowStockAsync(LowStockAlert alert, CancellationToken cancellationToken = default)
        {
            return _hub.Clients.All.SendAsync("LowStockAlert", alert, cancellationToken);
        }
    }
}
