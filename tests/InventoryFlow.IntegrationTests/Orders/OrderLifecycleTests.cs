using FluentAssertions;
using InventoryFlow.Application.Features.Orders.Commands.CancelOrder;
using InventoryFlow.Application.Features.Orders.Commands.CreateOrder;
using InventoryFlow.Application.Features.Orders.Commands.ShipOrder;
using InventoryFlow.Domain.Entities;
using InventoryFlow.Domain.Exceptions;
using InventoryFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryFlow.IntegrationTests.Orders
{
    public class OrderLifecycleTests : IClassFixture<DatabaseFixture>
    {
        private readonly DatabaseFixture _fixture;

        public OrderLifecycleTests(DatabaseFixture fixture)
        {
            _fixture = fixture;
        }

        // 10 units in stock, one order of 3 placed by a fresh customer
        private async Task<(Guid OrderId, Guid ProductId, Guid CustomerId)> SeedOrderAsync()
        {
            Guid productId, warehouseId;

            await using var seed = _fixture.CreateContext();

            var product = Product.Create($"SKU-{Guid.NewGuid():N}", "Lifecycle Widget", 10m, "Test");
            var warehouse = Warehouse.Create("Lifecycle Warehouse", "Test City");
            seed.Products.Add(product);
            seed.Warehouses.Add(warehouse);
            seed.StockItems.Add(StockItem.Create(product.Id, warehouse.Id, 10, 1));
            await seed.SaveChangesAsync();

            productId = product.Id;
            warehouseId = warehouse.Id;

            var customerId = Guid.NewGuid();
            await using var ctx = _fixture.CreateContext();
            var create = new CreateOrderCommandHandler(new UnitOfWork(ctx), new TestCurrentUser(customerId));
            var result = await create.Handle(
                new CreateOrderCommand(warehouseId, new List<OrderLineRequest> { new(productId, 3) }),
                CancellationToken.None);

            return (result.OrderId, productId, customerId);
        }

        private async Task<StockItem> GetStockAsync(Guid productId)
        {
            await using var ctx = _fixture.CreateContext();
            return await ctx.StockItems.AsNoTracking().SingleAsync(s => s.ProductId == productId);
        }

        [Fact]
        public async Task Cancel_ReservedOrder_ReleasesReservedStock()
        {
            var (orderId, productId, customerId) = await SeedOrderAsync();
            (await GetStockAsync(productId)).QuantityReserved.Should().Be(3);

            await using var ctx = _fixture.CreateContext();
            var handler = new CancelOrderCommandHandler(new UnitOfWork(ctx), new TestCurrentUser(customerId));
            await handler.Handle(new CancelOrderCommand(orderId), CancellationToken.None);

            var stock = await GetStockAsync(productId);
            stock.QuantityReserved.Should().Be(0);
            stock.QuantityOnHand.Should().Be(10);
        }

        [Fact]
        public async Task Ship_ReservedOrder_ConsumesStock()
        {
            var (orderId, productId, _) = await SeedOrderAsync();

            await using var ctx = _fixture.CreateContext();
            await new ShipOrderCommandHandler(new UnitOfWork(ctx))
                .Handle(new ShipOrderCommand(orderId), CancellationToken.None);

            var stock = await GetStockAsync(productId);
            stock.QuantityOnHand.Should().Be(7);
            stock.QuantityReserved.Should().Be(0);
        }

        [Fact]
        public async Task Cancel_ShippedOrder_IsRejectedAndStockStaysConsumed()
        {
            var (orderId, productId, customerId) = await SeedOrderAsync();

            await using (var shipCtx = _fixture.CreateContext())
                await new ShipOrderCommandHandler(new UnitOfWork(shipCtx))
                    .Handle(new ShipOrderCommand(orderId), CancellationToken.None);

            await using var ctx = _fixture.CreateContext();
            var handler = new CancelOrderCommandHandler(new UnitOfWork(ctx), new TestCurrentUser(customerId));

            var act = () => handler.Handle(new CancelOrderCommand(orderId), CancellationToken.None);

            await act.Should().ThrowAsync<DomainException>();
            (await GetStockAsync(productId)).QuantityOnHand.Should().Be(7);
        }
    }
}
