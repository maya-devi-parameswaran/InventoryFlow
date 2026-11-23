using InventoryFlow.Application.Common.Exceptions;
using InventoryFlow.Application.Common.Interfaces;
using InventoryFlow.Domain.Exceptions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryFlow.Application.Features.Orders.Commands.ShipOrder
{
    public record ShipOrderCommand(Guid OrderId) : IRequest;

    public class ShipOrderCommandHandler : IRequestHandler<ShipOrderCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ShipOrderCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task Handle(ShipOrderCommand request, CancellationToken cancellationToken)
        {
            var order = await _unitOfWork.Orders.GetByIdWithItemsAsync(request.OrderId, cancellationToken)
                ?? throw new NotFoundException("Order", request.OrderId);

            order.MarkAsShipped(); // throws unless Reserved

            foreach (var item in order.Items)
            {
                var stock = await _unitOfWork.StockItems.GetByProductAndWarehouseAsync(
                    item.ProductId, order.WarehouseId, cancellationToken)
                    ?? throw new DomainException($"Stock record missing for product {item.ProductSku}.");

                stock.FulfillReservation(item.Quantity);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
