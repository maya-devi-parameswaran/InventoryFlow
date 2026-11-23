using InventoryFlow.Application.Common.Interfaces;
using InventoryFlow.Domain.Constants;
using InventoryFlow.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryFlow.Application.Features.Orders
{
    public static class OrderAccessExtensions
    {
        public static bool CanBeAccessedBy(this Order order, ICurrentUserService user) =>
        user.IsInRole(Roles.Admin)
        || user.IsInRole(Roles.WarehouseStaff)
        || order.CustomerId == user.UserId;
    }
}
