using InventoryFlow.Application.Common.Interfaces;
using InventoryFlow.Application.Common.Models;
using InventoryFlow.Domain.Events;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryFlow.Application.Features.StockItems.EventHandlers
{
    public class LowStockEventHandler : INotificationHandler<DomainEventNotification<LowStockEvent>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStockNotifier _notifier;
        private readonly ILogger<LowStockEventHandler> _logger;

        public LowStockEventHandler(IUnitOfWork unitOfWork, IStockNotifier notifier, ILogger<LowStockEventHandler> logger)
            => (_unitOfWork, _notifier, _logger) = (unitOfWork, notifier, logger);

        public async Task Handle(DomainEventNotification<LowStockEvent> notification, CancellationToken cancellationToken)
        {
            var e = notification.DomainEvent;

            var product = await _unitOfWork.Products.GetByIdAsync(e.ProductId, cancellationToken);
            var warehouse = await _unitOfWork.Warehouses.GetByIdAsync(e.WarehouseId, cancellationToken);
            if (product is null || warehouse is null) return;

            try
            {
                await _notifier.NotifyLowStockAsync(new LowStockAlert(
                    product.Id, product.Sku, product.Name,
                    warehouse.Id, warehouse.Name,
                    e.QuantityOnHand, e.ReorderThreshold), cancellationToken);
            }
            catch (Exception ex)
            {
                // The order has already been committed. A failed notification must not turn it into an error.
                _logger.LogError(ex, "Failed to send low-stock alert for product {ProductId}", e.ProductId);
            }
        }
    }
}
