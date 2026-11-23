using InventoryFlow.Application.Common.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryFlow.Application.Features.Orders.Queries
{
    public record GetMyOrdersQuery : IRequest<List<OrderDto>>;

    public class GetMyOrdersQueryHandler : IRequestHandler<GetMyOrdersQuery, List<OrderDto>>
    {
        private readonly ICurrentUserService _currentUser;
        private readonly IUnitOfWork _unitOfWork;

        public GetMyOrdersQueryHandler(ICurrentUserService currentUser, IUnitOfWork unitOfWork)
        {
            _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        public async Task<List<OrderDto>> Handle(GetMyOrdersQuery request, CancellationToken cancellationToken)
        {
            var customerId = _currentUser?.UserId
                ?? throw new UnauthorizedAccessException("Could not determine the current user.");

            var orders = await _unitOfWork.Orders.GetByCustomerIdAsync(customerId, cancellationToken);
            return orders.Select(OrderDto.From).ToList();
        }
    }
}
