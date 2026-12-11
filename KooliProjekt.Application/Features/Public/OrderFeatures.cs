using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public;

public class GetMyOrdersQuery : IRequest<OperationResult<IList<OrderDto>>> { }

public class GetMyOrdersQueryHandler : IRequestHandler<GetMyOrdersQuery, OperationResult<IList<OrderDto>>>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IUserProvider _userProvider;

    public GetMyOrdersQueryHandler(IOrderRepository orderRepository, IUserProvider userProvider)
    {
        _orderRepository = orderRepository;
        _userProvider = userProvider;
    }

    public async Task<OperationResult<IList<OrderDto>>> Handle(GetMyOrdersQuery request, CancellationToken cancellationToken)
    {
        var userId = CurrentUser.GetId(_userProvider);
        if (!userId.HasValue) return new OperationResult<IList<OrderDto>>().AddError("Current user was not found.");
        var orders = await _orderRepository.Query.AsNoTracking().Where(o => o.UserId == userId.Value && o.OrderState != "cart").OrderByDescending(o => o.OrderDate)
            .Select(o => new OrderDto { Id = o.Id, OrderDate = o.OrderDate, OrderState = o.OrderState, UserId = o.UserId })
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
    private readonly IOrderRepository _orderRepository;
    private readonly IUserProvider _userProvider;

    public GetMyOrderDetailQueryHandler(IOrderRepository orderRepository, IUserProvider userProvider)
    {
        _orderRepository = orderRepository;
        _userProvider = userProvider;
    }

    public async Task<OperationResult<CartDto>> Handle(GetMyOrderDetailQuery request, CancellationToken cancellationToken)
    {
        var userId = CurrentUser.GetId(_userProvider);
        if (!userId.HasValue) return OperationResult<CartDto>.NotFound("Current user was not found.");
        var order = await _orderRepository.Query.AsNoTracking().Where(o => o.Id == request.OrderId && o.UserId == userId.Value && o.OrderState != "cart")
            .SingleOrDefaultAsync(cancellationToken);
        return order == null ? OperationResult<CartDto>.NotFound("Order not found.") : OperationResult<CartDto>.Success(PublicMapping.ToCartDto(order));
    }
}
