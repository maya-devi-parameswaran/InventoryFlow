// Persistence/UnitOfWork.cs
using InventoryFlow.Application.Common.Exceptions;
using InventoryFlow.Application.Common.Interfaces;
using InventoryFlow.Domain.Common;
using InventoryFlow.Infrastructure.Persistence.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace InventoryFlow.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
   
    private readonly IPublisher? _publisher;

    public IOrderRepository Orders { get; }
    public IStockItemRepository StockItems { get; }

    public IProductRepository Products { get; }

    public IWarehouseRepository Warehouses { get; }

    public UnitOfWork(ApplicationDbContext context, IPublisher? publisher = null)
    {
        _context = context;
        Orders = new OrderRepository(context);
        StockItems = new StockItemRepository(context);
        Products = new ProductRepository(context);
        Warehouses = new WarehouseRepository(context);
        _publisher = publisher;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Collect before saving, while the tracker still knows which entities changed
        var entitiesWithEvents = _context.ChangeTracker.Entries<BaseEntity>()
            .Select(e => e.Entity)
            .Where(e => e.DomainEvents.Count > 0)
            .ToList();
        var domainEvents = entitiesWithEvents.SelectMany(e => e.DomainEvents).ToList();

        int result;

        try
        {
            result = await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex) 
        {
            throw new ConcurrencyException("The data was modified by another request.", ex);
        }

        // Committed. Only now is it safe to tell the outside world.
        foreach (var entity in entitiesWithEvents)
            entity.ClearDomainEvents();

        if (_publisher is not null)
        {
            foreach (var domainEvent in domainEvents)
            {
                var notificationType = typeof(Application.Common.Models.DomainEventNotification<>)
                    .MakeGenericType(domainEvent.GetType());
                var notification = Activator.CreateInstance(notificationType, domainEvent)!;
                await _publisher.Publish(notification, cancellationToken);
            }
        }

        return result;
    }

    public void ClearChangeTracker()
    {
        _context.ChangeTracker.Clear();
    }    
}