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

namespace KooliProjekt.Application.Features.orderlines;

public class OrderLineListQueryHandler : IRequestHandler<OrderLineListQuery, OperationResult<PagedResult<OrderLineDto>>>
{
    private readonly ApplicationDbContext _context;

    public OrderLineListQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<OperationResult<PagedResult<OrderLineDto>>> Handle(
        OrderLineListQuery request,
        CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize < 1 ? 10 : request.PageSize;
        if (request.Id <= 0 || request.OrderId <= 0 || request.ProductId <= 0 ||
            (request.MinPrice.HasValue && request.MaxPrice.HasValue && request.MinPrice > request.MaxPrice) ||
            (request.MaxPrice.HasValue && request.MaxPrice < 0.01m) ||
            (request.MinPrice.HasValue && request.MinPrice > 10000m) ||
            (request.MinQuantity.HasValue && request.MaxQuantity.HasValue && request.MinQuantity > request.MaxQuantity) ||
            (request.MaxQuantity.HasValue && request.MaxQuantity < 1) ||
            (request.MinQuantity.HasValue && request.MinQuantity > 1000) ||
            (request.MinTotalPrice.HasValue && request.MaxTotalPrice.HasValue && request.MinTotalPrice > request.MaxTotalPrice) ||
            (request.MaxTotalPrice.HasValue && request.MaxTotalPrice < 0.01m) ||
            (request.MinTotalPrice.HasValue && request.MinTotalPrice > 10000000m))
        {
            return OperationResult<PagedResult<OrderLineDto>>.Success(PagedResult<OrderLineDto>.Empty(page, pageSize));
        }

        var query = _context.OrderLines.AsNoTracking();
        if (request.Id.HasValue)
        {
            query = query.Where(orderLine => orderLine.Id == request.Id.Value);
        }
        if (request.OrderId.HasValue)
        {
            query = query.Where(orderLine => orderLine.OrderId == request.OrderId.Value);
        }
        if (request.ProductId.HasValue)
        {
            query = query.Where(orderLine => orderLine.ProductId == request.ProductId.Value);
        }
        if (request.MinPrice.HasValue)
        {
            query = query.Where(orderLine => orderLine.Price >= request.MinPrice.Value);
        }
        if (request.MaxPrice.HasValue)
        {
            query = query.Where(orderLine => orderLine.Price <= request.MaxPrice.Value);
        }
        if (request.MinQuantity.HasValue)
        {
            query = query.Where(orderLine => orderLine.Quantity >= request.MinQuantity.Value);
        }
        if (request.MaxQuantity.HasValue)
        {
            query = query.Where(orderLine => orderLine.Quantity <= request.MaxQuantity.Value);
        }
        if (request.MinTotalPrice.HasValue)
        {
            query = query.Where(orderLine => orderLine.Price * orderLine.Quantity >= request.MinTotalPrice.Value);
        }
        if (request.MaxTotalPrice.HasValue)
        {
            query = query.Where(orderLine => orderLine.Price * orderLine.Quantity <= request.MaxTotalPrice.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        if (totalCount == 0)
        {
            return OperationResult<PagedResult<OrderLineDto>>.Success(PagedResult<OrderLineDto>.Empty(page, pageSize));
        }

        var items = await query
            .OrderBy(ol => ol.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(ol => new OrderLineDto
            {
                Id = ol.Id,
                Price = ol.Price,
                Quantity = ol.Quantity,
                TotalPrice = ol.Price * ol.Quantity,
                ProductId = ol.ProductId,
                OrderId = ol.OrderId
            })
            .ToListAsync(cancellationToken);

        var result = new PagedResult<OrderLineDto>
        {
            Results = items,
            CurrentPage = page,
            PageCount = (int)Math.Ceiling((double)totalCount / pageSize),
            PageSize = pageSize,
            RowCount = totalCount
        };

        return OperationResult<PagedResult<OrderLineDto>>.Success(result);
    }
}
