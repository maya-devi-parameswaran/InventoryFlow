using InventoryFlow.Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryFlow.IntegrationTests
{
    public class TestCurrentUser(Guid userId, params string[] roles) : ICurrentUserService
    {
        public Guid? UserId => userId;

        public bool IsInRole(string role)
        {
           return roles.Contains(role);
        }
    }
}
