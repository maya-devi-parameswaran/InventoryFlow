using InventoryFlow.Application.Common;
using InventoryFlow.Application.Common.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryFlow.Application.Features.Products.Queries.GetAllProducts
{
    public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, List<ProductDto>>
    {
        private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICacheService _cache;

        public GetAllProductsQueryHandler(IUnitOfWork unitOfWork, ICacheService cache) => (_unitOfWork,_cache) = (unitOfWork,cache);

        public async Task<List<ProductDto>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
        {
            var cached = await _cache.GetAsync<List<ProductDto>>(CacheKeys.AllProducts, cancellationToken);
            if (cached is not null)
                return cached;

            var products = await _unitOfWork.Products.GetAllAsync(cancellationToken);
            var dtos = products.Select(p => new ProductDto(
                p.Id, p.Sku, p.Name, p.Description, p.Price, p.Category, p.IsActive
            )).ToList();

            await _cache.SetAsync(CacheKeys.AllProducts, dtos, CacheDuration, cancellationToken);

            return dtos;
        }
    }
}
