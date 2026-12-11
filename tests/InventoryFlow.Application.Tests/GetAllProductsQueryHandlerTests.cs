using FluentAssertions;
using InventoryFlow.Application.Common.Interfaces;
using InventoryFlow.Application.Features.Products.Queries.GetAllProducts;
using InventoryFlow.Domain.Entities;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace InventoryFlow.Application.Tests
{
    public class GetAllProductsQueryHandlerTests
    {
        private sealed class InMemoryCache : ICacheService
        {
            private readonly Dictionary<string, object> _store = new();

            public Task<T?> GetAsync<T>(string key, CancellationToken ct = default)
                => Task.FromResult(_store.TryGetValue(key, out var v) ? (T?)v : default);

            public Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken ct = default)
            {
                _store[key] = value!;
                return Task.CompletedTask;
            }

            public Task RemoveAsync(string key, CancellationToken ct = default)
            {
                _store.Remove(key);
                return Task.CompletedTask;
            }
        }

        [Fact]
        public async Task Handle_CalledTwice_ShouldHitTheDatabaseOnlyOnce()
        {
            var repo = new Mock<IProductRepository>();
            repo.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Product> { Product.Create("SKU-1", "Widget", 10m, "Tools") });

            var uow = new Mock<IUnitOfWork>();
            uow.Setup(u => u.Products).Returns(repo.Object);

            var handler = new GetAllProductsQueryHandler(uow.Object, new InMemoryCache());

            var first = await handler.Handle(new GetAllProductsQuery(), CancellationToken.None);
            var second = await handler.Handle(new GetAllProductsQuery(), CancellationToken.None);

            //first.Should().HaveCount(1);
            //second.Should().BeEquivalentTo(first);
            repo.Verify(r => r.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
