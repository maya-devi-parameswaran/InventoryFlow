using InventoryFlow.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryFlow.Application.Features.Orders
{
    public record OrderDto(
        Guid Id, string OrderNumber, Guid CustomerId, Guid WarehouseId, string Status,
    decimal TotalAmount, DateTime CreatedAtUtc, DateTime? ShippedAtUtc, DateTime? CancelledAtUtc,
    List<OrderItemDto> Items)
    {
        public static OrderDto From(Order o) => new(
       o.Id, o.OrderNumber, o.CustomerId, o.WarehouseId, o.Status.ToString(),
       o.TotalAmount, o.CreatedAtUtc, o.ShippedAtUtc, o.CancelledAtUtc,
       o.Items.Select(i => new OrderItemDto(i.ProductId, i.ProductSku, i.Quantity, i.UnitPrice, i.LineTotal)).ToList());
    }

    public record OrderItemDto(
        Guid ProductId, string ProductSku, int Quantity, decimal UnitPrice, decimal LineTotal);
}
