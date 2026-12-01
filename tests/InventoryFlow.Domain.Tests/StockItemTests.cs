using FluentAssertions;
using InventoryFlow.Domain.Entities;
using InventoryFlow.Domain.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryFlow.Domain.Tests
{
    public class StockItemTests
    {
        [Fact]
        public void FulfillReservation_CrossingThreshold_RaisesLowStockEvent()
        {
            var stock = StockItem.Create(Guid.NewGuid(), Guid.NewGuid(), initialQuantity: 10, reorderThreshold: 5);
            stock.Reserve(6);

            stock.FulfillReservation(6); // on hand 4 <= 5

            stock.DomainEvents.Should().ContainSingle(e => e is LowStockEvent);
        }

        [Fact]
        public void FulfillReservation_StayingAboveThreshold_RaisesNoEvent()
        {
            var stock = StockItem.Create(Guid.NewGuid(), Guid.NewGuid(), 10, 5);
            stock.Reserve(2);

            stock.FulfillReservation(2); // on hand 8

            stock.DomainEvents.Should().BeEmpty();
        }

        [Fact]
        public void FulfillReservation_WhenAlreadyBelowThreshold_RaisesNoDuplicateEvent()
        {
            var stock = StockItem.Create(Guid.NewGuid(), Guid.NewGuid(), 4, 5);
            stock.Reserve(1);

            stock.FulfillReservation(1);

            stock.DomainEvents.Should().BeEmpty();
        }
    }
}
