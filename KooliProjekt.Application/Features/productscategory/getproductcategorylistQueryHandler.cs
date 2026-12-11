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

namespace KooliProjekt.Application.Features.ProductCategories;

public class GetProductCategoryListQueryHandler : IRequestHandler<GetProductCategoryListQuery, OperationResult<PagedResult<ProductCategoryDto>>>
{
    private readonly ApplicationDbContext _context;

    public GetProductCategoryListQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<OperationResult<PagedResult<ProductCategoryDto>>> Handle(
        GetProductCategoryListQuery request,
        CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize < 1 ? 10 : request.PageSize;
        if (request.Id <= 0 || (request.Name != null && string.IsNullOrWhiteSpace(request.Name)))
        {
            return OperationResult<PagedResult<ProductCategoryDto>>.Success(PagedResult<ProductCategoryDto>.Empty(page, pageSize));
        }

        var query = _context.ProductCategories.AsNoTracking();
        if (request.Id.HasValue)
        {
            query = query.Where(category => category.Id == request.Id.Value);
        }
        if (request.Name != null)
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

        var totalCount = await query.CountAsync(cancellationToken);
        if (totalCount == 0)
        {
            return OperationResult<PagedResult<ProductCategoryDto>>.Success(PagedResult<ProductCategoryDto>.Empty(page, pageSize));
        }


        var items = await query
            .OrderBy(c => c.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new ProductCategoryDto
            {
                Id = c.Id,
                Name = c.Name
            })
            .ToListAsync(cancellationToken);

        var result = new PagedResult<ProductCategoryDto>
        {
            Results = items,
            CurrentPage = page,
            PageCount = (int)Math.Ceiling((double)totalCount / pageSize),
            PageSize = pageSize,
            RowCount = totalCount
        };

        return OperationResult<PagedResult<ProductCategoryDto>>.Success(result);
    }
}