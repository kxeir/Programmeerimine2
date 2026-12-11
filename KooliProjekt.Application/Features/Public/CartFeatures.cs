using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public;

public class GetMyCartQuery : IRequest<OperationResult<CartDto>> { }

public class GetMyCartQueryHandler : IRequestHandler<GetMyCartQuery, OperationResult<CartDto>>
{
    private readonly ApplicationDbContext _context;
    private readonly IUserProvider _userProvider;

    public GetMyCartQueryHandler(ApplicationDbContext context, IUserProvider userProvider)
    {
        _context = context;
        _userProvider = userProvider;
    }

    public async Task<OperationResult<CartDto>> Handle(GetMyCartQuery request, CancellationToken cancellationToken)
    {
        var userId = CurrentUser.GetId(_userProvider);
        if (!userId.HasValue) return OperationResult<CartDto>.NotFound("Current user was not found.");
        var cart = await CartQuery(_context, userId.Value).FirstOrDefaultAsync(cancellationToken);
        return cart == null
            ? OperationResult<CartDto>.Success(new CartDto { OrderState = "cart" })
            : OperationResult<CartDto>.Success(PublicMapping.ToCartDto(cart));
    }

    internal static IQueryable<Order> CartQuery(ApplicationDbContext context, int userId) => context.Orders
        .Where(order => order.UserId == userId && order.OrderState == "cart")
        .Include(order => order.OrderLines)
            .ThenInclude(orderLine => orderLine.Product);
}

public class AddProductToCartCommand : IRequest<OperationResult<CartDto>>, ITransactional
{
    public int ProductId { get; set; }
    public int Quantity { get; set; } = 1;
}

public class AddProductToCartCommandHandler : IRequestHandler<AddProductToCartCommand, OperationResult<CartDto>>
{
    private readonly ApplicationDbContext _context;
    private readonly IUserProvider _userProvider;

    public AddProductToCartCommandHandler(ApplicationDbContext context, IUserProvider userProvider)
    {
        _context = context;
        _userProvider = userProvider;
    }

    public async Task<OperationResult<CartDto>> Handle(AddProductToCartCommand request, CancellationToken cancellationToken)
    {
        var userId = CurrentUser.GetId(_userProvider);
        if (!userId.HasValue) return OperationResult<CartDto>.NotFound("Current user was not found.");
        if (request.Quantity <= 0) return new OperationResult<CartDto>().AddError("Quantity must be greater than zero.");
        var product = await _context.Products.SingleOrDefaultAsync(item => item.id == request.ProductId, cancellationToken);
        if (product == null) return OperationResult<CartDto>.NotFound("Product not found.");

        var cart = await GetMyCartQueryHandler.CartQuery(_context, userId.Value).FirstOrDefaultAsync(cancellationToken);
        if (cart == null)
        {
            cart = new Order { UserId = userId.Value, OrderState = "cart" };
            _context.Orders.Add(cart);
        }

        var line = cart.OrderLines.SingleOrDefault(item => item.ProductId == product.id);
        if (line == null)
        {
            cart.OrderLines.Add(new OrderLine { ProductId = product.id, Price = product.price, Quantity = request.Quantity });
        }
        else
        {
            line.Quantity += request.Quantity;
            line.Price = product.price;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return OperationResult<CartDto>.Success(PublicMapping.ToCartDto(cart));
    }
}

public class UpdateCartItemCommand : IRequest<OperationResult<CartDto>>, ITransactional
{
    public int ItemId { get; set; }
    public int Quantity { get; set; }
}

public class UpdateCartItemCommandHandler : IRequestHandler<UpdateCartItemCommand, OperationResult<CartDto>>
{
    private readonly ApplicationDbContext _context;
    private readonly IUserProvider _userProvider;

    public UpdateCartItemCommandHandler(ApplicationDbContext context, IUserProvider userProvider)
    {
        _context = context;
        _userProvider = userProvider;
    }

    public async Task<OperationResult<CartDto>> Handle(UpdateCartItemCommand request, CancellationToken cancellationToken)
    {
        var userId = CurrentUser.GetId(_userProvider);
        if (!userId.HasValue) return OperationResult<CartDto>.NotFound("Current user was not found.");
        var cart = await GetMyCartQueryHandler.CartQuery(_context, userId.Value).FirstOrDefaultAsync(cancellationToken);
        var item = cart?.OrderLines.SingleOrDefault(line => line.Id == request.ItemId);
        if (cart == null || item == null) return OperationResult<CartDto>.NotFound("Cart item not found.");
        if (request.Quantity <= 0) cart.OrderLines.Remove(item); else item.Quantity = request.Quantity;
        await _context.SaveChangesAsync(cancellationToken);
        return OperationResult<CartDto>.Success(PublicMapping.ToCartDto(cart));
    }
}

public class RemoveCartItemCommand : IRequest<OperationResult<CartDto>>, ITransactional
{
    public int ItemId { get; set; }
}

public class RemoveCartItemCommandHandler : IRequestHandler<RemoveCartItemCommand, OperationResult<CartDto>>
{
    private readonly ApplicationDbContext _context;
    private readonly IUserProvider _userProvider;

    public RemoveCartItemCommandHandler(ApplicationDbContext context, IUserProvider userProvider)
    {
        _context = context;
        _userProvider = userProvider;
    }

    public async Task<OperationResult<CartDto>> Handle(RemoveCartItemCommand request, CancellationToken cancellationToken)
    {
        var userId = CurrentUser.GetId(_userProvider);
        if (!userId.HasValue) return OperationResult<CartDto>.NotFound("Current user was not found.");
        var cart = await GetMyCartQueryHandler.CartQuery(_context, userId.Value).FirstOrDefaultAsync(cancellationToken);
        var item = cart?.OrderLines.SingleOrDefault(line => line.Id == request.ItemId);
        if (cart == null || item == null) return OperationResult<CartDto>.NotFound("Cart item not found.");
        cart.OrderLines.Remove(item);
        await _context.SaveChangesAsync(cancellationToken);
        return OperationResult<CartDto>.Success(PublicMapping.ToCartDto(cart));
    }
}

public class CheckoutCartCommand : IRequest<OperationResult<CartDto>>, ITransactional { }

public class CheckoutCartCommandHandler : IRequestHandler<CheckoutCartCommand, OperationResult<CartDto>>
{
    private readonly ApplicationDbContext _context;
    private readonly IUserProvider _userProvider;

    public CheckoutCartCommandHandler(ApplicationDbContext context, IUserProvider userProvider)
    {
        _context = context;
        _userProvider = userProvider;
    }

    public async Task<OperationResult<CartDto>> Handle(CheckoutCartCommand request, CancellationToken cancellationToken)
    {
        var userId = CurrentUser.GetId(_userProvider);
        if (!userId.HasValue) return OperationResult<CartDto>.NotFound("Current user was not found.");
        var cart = await GetMyCartQueryHandler.CartQuery(_context, userId.Value).FirstOrDefaultAsync(cancellationToken);
        if (cart == null || cart.OrderLines.Count == 0) return new OperationResult<CartDto>().AddError("Your cart is empty.");
        cart.OrderState = "pending";
        await _context.SaveChangesAsync(cancellationToken);
        return OperationResult<CartDto>.Success(PublicMapping.ToCartDto(cart));
    }
}
