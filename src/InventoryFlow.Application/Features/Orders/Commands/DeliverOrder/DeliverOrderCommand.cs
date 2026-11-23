using InventoryFlow.Application.Common.Exceptions;
using InventoryFlow.Application.Common.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryFlow.Application.Features.Orders.Commands.DeliverOrder
{
    public record DeliverOrderCommand(Guid OrderId) : IRequest;

    public class DeliverOrderCommandHandler : IRequestHandler<DeliverOrderCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeliverOrderCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(DeliverOrderCommand request, CancellationToken cancellationToken)
        {
            var order = await _unitOfWork.Orders.GetByIdWithItemsAsync(request.OrderId, cancellationToken)
            ?? throw new NotFoundException("Order", request.OrderId);

            order.MarkAsDelivered(); // throws unless Shipped
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
