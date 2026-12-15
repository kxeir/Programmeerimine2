using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public;

public class GetPublicProductsQuery : IRequest<OperationResult<IList<ProductDto>>>
{
    public string Search { get; set; }
    public int? ProductCategoryId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
}

public class GetPublicProductsQueryHandler : IRequestHandler<GetPublicProductsQuery, OperationResult<IList<ProductDto>>>
{
    private readonly ApplicationDbContext _context;

    public GetPublicProductsQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<OperationResult<IList<ProductDto>>> Handle(GetPublicProductsQuery request, CancellationToken cancellationToken)
    {
        if (request.ProductCategoryId <= 0 || request.MinPrice > request.MaxPrice)
        {
            return OperationResult<IList<ProductDto>>.Success(Array.Empty<ProductDto>());
        }

        var query = _context.Products.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            query = query.Where(product => product.Name.Contains(search) ||
                (product.description != null && product.description.Contains(search)));
        }
        if (request.ProductCategoryId.HasValue)
        {
            query = query.Where(product => product.productCategoryId == request.ProductCategoryId.Value);
        }
        if (request.MinPrice.HasValue)
        {
            query = query.Where(product => product.price >= request.MinPrice.Value);
        }
        if (request.MaxPrice.HasValue)
        {
            query = query.Where(product => product.price <= request.MaxPrice.Value);
        }

        var products = await query.OrderBy(product => product.id)
            .Select(product => new ProductDto
            {
                Id = product.id,
                Name = product.Name,
                Description = product.description,
                Price = product.price,
                ProductCategoryId = product.productCategoryId
            })
            .ToListAsync(cancellationToken);

        return OperationResult<IList<ProductDto>>.Success(products);
    }
}

public class GetPublicProductCategoriesQuery : IRequest<OperationResult<IList<ProductCategoryDto>>>
{
    public string Name { get; set; }
    public bool? HasProducts { get; set; }
}

public class GetPublicProductCategoriesQueryHandler : IRequestHandler<GetPublicProductCategoriesQuery, OperationResult<IList<ProductCategoryDto>>>
{
    private readonly ApplicationDbContext _context;

    public GetPublicProductCategoriesQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<OperationResult<IList<ProductCategoryDto>>> Handle(GetPublicProductCategoriesQuery request, CancellationToken cancellationToken)
    {
        var query = _context.ProductCategories.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(request.Name))
        {
            var name = request.Name.Trim();
            query = query.Where(category => category.Name.Contains(name));
        }
        if (request.HasProducts.HasValue)
        {
            query = request.HasProducts.Value
                ? query.Where(category => category.Products.Any())
                : query.Where(category => !category.Products.Any());
        }

        var categories = await query.OrderBy(category => category.Id)
            .Select(category => new ProductCategoryDto { Id = category.Id, Name = category.Name })
            .ToListAsync(cancellationToken);

        return OperationResult<IList<ProductCategoryDto>>.Success(categories);
    }
}
