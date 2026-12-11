using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public;

public class GetMyOrdersQuery : IRequest<OperationResult<IList<OrderDto>>> { }

public class GetMyOrdersQueryHandler : IRequestHandler<GetMyOrdersQuery, OperationResult<IList<OrderDto>>>
{
    private readonly ApplicationDbContext _context;
    private readonly IUserProvider _userProvider;

    public GetMyOrdersQueryHandler(ApplicationDbContext context, IUserProvider userProvider)
    {
        _context = context;
        _userProvider = userProvider;
    }

    public async Task<OperationResult<IList<OrderDto>>> Handle(GetMyOrdersQuery request, CancellationToken cancellationToken)
    {
        var userId = CurrentUser.GetId(_userProvider);
        if (!userId.HasValue)
        {
            return new OperationResult<IList<OrderDto>>().AddError("Current user was not found.");
        }

        var orders = await _context.Orders.AsNoTracking()
            .Where(order => order.UserId == userId.Value && order.OrderState != "cart")
            .OrderByDescending(order => order.OrderDate)
            .Select(order => new OrderDto
            {
                Id = order.Id,
                OrderDate = order.OrderDate,
                OrderState = order.OrderState,
                UserId = order.UserId
            })
            .ToListAsync(cancellationToken);

        return OperationResult<IList<OrderDto>>.Success(orders);
    }
}

public class GetMyOrderDetailQuery : IRequest<OperationResult<CartDto>>
{
    public int OrderId { get; set; }
}

public class GetMyOrderDetailQueryHandler : IRequestHandler<GetMyOrderDetailQuery, OperationResult<CartDto>>
{
    private readonly ApplicationDbContext _context;
    private readonly IUserProvider _userProvider;

    public GetMyOrderDetailQueryHandler(ApplicationDbContext context, IUserProvider userProvider)
    {
        _context = context;
        _userProvider = userProvider;
    }

    public async Task<OperationResult<CartDto>> Handle(GetMyOrderDetailQuery request, CancellationToken cancellationToken)
    {
        var userId = CurrentUser.GetId(_userProvider);
        if (!userId.HasValue)
        {
            return OperationResult<CartDto>.NotFound("Current user was not found.");
        }

        var order = await _context.Orders.AsNoTracking()
            .Where(order => order.Id == request.OrderId && order.UserId == userId.Value && order.OrderState != "cart")
            .Include(order => order.OrderLines)
                .ThenInclude(orderLine => orderLine.Product)
            .SingleOrDefaultAsync(cancellationToken);

        return order == null
            ? OperationResult<CartDto>.NotFound("Order not found.")
            : OperationResult<CartDto>.Success(PublicMapping.ToCartDto(order));
    }
}
