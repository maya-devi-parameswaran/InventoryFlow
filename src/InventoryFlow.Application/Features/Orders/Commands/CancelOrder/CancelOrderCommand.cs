using InventoryFlow.Application.Common.Exceptions;
using InventoryFlow.Application.Common.Interfaces;
using InventoryFlow.Domain.Enums;
using InventoryFlow.Domain.Exceptions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryFlow.Application.Features.Orders.Commands.CancelOrder
{
    public record CancelOrderCommand(Guid OrderId) : IRequest;

    public class CancelOrderCommandHandler : IRequestHandler<CancelOrderCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public CancelOrderCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task Handle(CancelOrderCommand request, CancellationToken cancellationToken)
        {
            var order = await _unitOfWork.Orders.GetByIdWithItemsAsync(request.OrderId, cancellationToken);

            if (order is null || !order.CanBeAccessedBy(_currentUser))
                throw new NotFoundException("Order", request.OrderId);

            var hadReservation = order.Status == OrderStatus.Reserved;

            order.Cancel(); // throws if Shipped / Delivered / already Cancelled

            if (hadReservation)
            {
                foreach (var item in order.Items)
                {
                    var stock = await _unitOfWork.StockItems.GetByProductAndWarehouseAsync(
                        item.ProductId, order.WarehouseId, cancellationToken)
                        ?? throw new DomainException($"Stock record missing for product {item.ProductSku}.");

                    stock.ReleaseReservation(item.Quantity);
                }
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
