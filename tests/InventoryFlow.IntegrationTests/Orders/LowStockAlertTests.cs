using FluentAssertions;
using InventoryFlow.Application.Common.Interfaces;
using InventoryFlow.Application.Common.Models;
using InventoryFlow.Application.Features.Orders.Commands.CreateOrder;
using InventoryFlow.Application.Features.Orders.Commands.ShipOrder;
using InventoryFlow.Application.Features.StockItems.EventHandlers;
using InventoryFlow.Domain.Entities;
using InventoryFlow.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryFlow.IntegrationTests.Orders
{
    public class LowStockAlertTests : IClassFixture<DatabaseFixture>
    {
        private readonly DatabaseFixture _fixture;
        public LowStockAlertTests(DatabaseFixture fixture) => _fixture = fixture;

        private sealed class RecordingNotifier : IStockNotifier
        {
            public List<LowStockAlert> Alerts { get; } = new();

            public Task NotifyLowStockAsync(LowStockAlert alert, CancellationToken cancellationToken = default)
            {
                Alerts.Add(alert);
                return Task.CompletedTask;
            }
        }

        [Fact]
        public async Task ShippingOrder_ThatDropsStockBelowThreshold_SendsOneAlertAfterCommit()
        {
            // Arrange: 20 units, threshold 5, order of 16
            Guid productId, warehouseId;
            await using (var seed = _fixture.CreateContext())
            {
                var product = Product.Create($"SKU-{Guid.NewGuid():N}", "Alert Widget", 10m, "Test");
                var warehouse = Warehouse.Create("Alert Warehouse", "Test City");
                seed.Products.Add(product);
                seed.Warehouses.Add(warehouse);
                seed.StockItems.Add(StockItem.Create(product.Id, warehouse.Id, 20, 5));
                await seed.SaveChangesAsync();
                productId = product.Id;
                warehouseId = warehouse.Id;
            }

            Guid orderId;
            await using (var ctx = _fixture.CreateContext())
            {
                var create = new CreateOrderCommandHandler(new UnitOfWork(ctx), new TestCurrentUser(Guid.NewGuid()));
                orderId = (await create.Handle(
                    new CreateOrderCommand(warehouseId, new List<OrderLineRequest> { new(productId, 16) }),
                    CancellationToken.None)).OrderId;
            }

            // A small real container, so the unit of work gets a real MediatR publisher
            var notifier = new RecordingNotifier();
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddDbContext<ApplicationDbContext>(o => o.UseNpgsql(_fixture.ConnectionString));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddSingleton<IStockNotifier>(notifier);
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(LowStockEventHandler).Assembly));

            await using var provider = services.BuildServiceProvider();
            await using var scope = provider.CreateAsyncScope();

            // Act
            await scope.ServiceProvider.GetRequiredService<IMediator>()
                .Send(new ShipOrderCommand(orderId));

            // Assert
            notifier.Alerts.Should().ContainSingle();
            var alert = notifier.Alerts.Single();
            alert.ProductId.Should().Be(productId);
            alert.QuantityOnHand.Should().Be(4);
            alert.ReorderThreshold.Should().Be(5);
        }
    }
}
