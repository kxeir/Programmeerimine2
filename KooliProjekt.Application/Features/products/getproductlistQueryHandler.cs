using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.products;

public class GetProductListQueryHandler : IRequestHandler<GetProductListQuery, OperationResult<PagedResult<ProductDto>>>
{
    private readonly ApplicationDbContext _context;

    public GetProductListQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<OperationResult<PagedResult<ProductDto>>> Handle(
        GetProductListQuery request,
        CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize < 1 ? 10 : request.PageSize;

        if (IsEmptyFilter(request.Search) || IsEmptyFilter(request.Name) || IsEmptyFilter(request.Description) ||
            request.Id <= 0 || request.ProductCategoryId <= 0 ||
            (request.MinPrice.HasValue && request.MaxPrice.HasValue && request.MinPrice > request.MaxPrice) ||
            (request.MaxPrice.HasValue && request.MaxPrice < 0.01m) ||
            (request.MinPrice.HasValue && request.MinPrice > 10000m))
        {
            return OperationResult<PagedResult<ProductDto>>.Success(PagedResult<ProductDto>.Empty(page, pageSize));
        }

        var query = _context.Products.AsNoTracking();
        if (request.Id.HasValue)
        {
            query = query.Where(product => product.id == request.Id.Value);
        }
        if (request.Search != null)
        {
            var search = request.Search.Trim();
            query = query.Where(product => product.Name.Contains(search) ||
                (product.description != null && product.description.Contains(search)));
        }
        if (request.Name != null)
        {
            var name = request.Name.Trim();
            query = query.Where(product => product.Name.Contains(name));
        }
        if (request.Description != null)
        {
            var description = request.Description.Trim();
            query = query.Where(product => product.description != null && product.description.Contains(description));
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
        if (request.HasDescription.HasValue)
        {
            query = request.HasDescription.Value
                ? query.Where(product => product.description != null && product.description.Trim() != string.Empty)
                : query.Where(product => product.description == null || product.description.Trim() == string.Empty);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        if (totalCount == 0)
        {
            return OperationResult<PagedResult<ProductDto>>.Success(PagedResult<ProductDto>.Empty(page, pageSize));
        }

        var items = await query
            .OrderBy(p => p.id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new ProductDto
            {
                Id = p.id,
                Name = p.Name,
                Description = p.description,
                Price = p.price,
                ProductCategoryId = p.productCategoryId
            })
            .ToListAsync(cancellationToken);

        var result = new PagedResult<ProductDto>
        {
            Results = items,
            CurrentPage = page,
            PageCount = (int)Math.Ceiling((double)totalCount / pageSize),
            PageSize = pageSize,
            RowCount = totalCount
        };

        return OperationResult<PagedResult<ProductDto>>.Success(result);
    }

    private static bool IsEmptyFilter(string value)
    {
        return value != null && string.IsNullOrWhiteSpace(value);
    }
}