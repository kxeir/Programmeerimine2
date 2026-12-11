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

namespace KooliProjekt.Application.Features.Orders;

public class GetOrderListQueryHandler : IRequestHandler<GetOrderListQuery, OperationResult<PagedResult<OrderDto>>>
{
    private readonly ApplicationDbContext _context;

    public GetOrderListQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<OperationResult<PagedResult<OrderDto>>> Handle(
        GetOrderListQuery request,
        CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize < 1 ? 10 : request.PageSize;
        if (request.Id <= 0 || request.UserId <= 0 ||
            (request.OrderState != null && string.IsNullOrWhiteSpace(request.OrderState)) ||
            (request.OrderDateFrom.HasValue && request.OrderDateTo.HasValue && request.OrderDateFrom > request.OrderDateTo))
        {
            return OperationResult<PagedResult<OrderDto>>.Success(PagedResult<OrderDto>.Empty(page, pageSize));
        }

        var query = _context.Orders.AsNoTracking();
        if (request.Id.HasValue)
        {
            query = query.Where(order => order.Id == request.Id.Value);
        }
        if (request.UserId.HasValue)
        {
            query = query.Where(order => order.UserId == request.UserId.Value);
        }
        if (request.OrderState != null)
        {
            var orderState = request.OrderState.Trim();
            query = query.Where(order => order.OrderState == orderState);
        }
        if (request.OrderDateFrom.HasValue)
        {
            query = query.Where(order => order.OrderDate >= request.OrderDateFrom.Value);
        }
        if (request.OrderDateTo.HasValue)
        {
            query = query.Where(order => order.OrderDate <= request.OrderDateTo.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        if (totalCount == 0)
        {
            return OperationResult<PagedResult<OrderDto>>.Success(PagedResult<OrderDto>.Empty(page, pageSize));
        }

        var items = await query
            .OrderBy(o => o.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(o => new OrderDto
            {
                Id = o.Id,
                OrderDate = o.OrderDate,
                OrderState = o.OrderState,
                UserId = o.UserId
            })
            .ToListAsync(cancellationToken);

        var result = new PagedResult<OrderDto>
        {
            Results = items,
            CurrentPage = page,
            PageCount = (int)Math.Ceiling((double)totalCount / pageSize),
            PageSize = pageSize,
            RowCount = totalCount
        };

        return OperationResult<PagedResult<OrderDto>>.Success(result);
    }
}