using InventoryFlow.Application.Common.Exceptions;
using InventoryFlow.Application.Common.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryFlow.Application.Features.Orders.Queries
{
    public record GetOrderByIdQuery(Guid OrderId) : IRequest<OrderDto>;

    // Add required fields and constructor for dependency injection
    public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public GetOrderByIdQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<OrderDto> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
        {
            var order = await _unitOfWork.Orders.GetByIdWithItemsAsync(request.OrderId, cancellationToken);

            if (order is null || !order.CanBeAccessedBy(_currentUser))
                throw new NotFoundException("Order", request.OrderId);

            return OrderDto.From(order);
        }
    }
}
