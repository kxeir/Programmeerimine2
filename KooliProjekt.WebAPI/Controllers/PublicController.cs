using System.Threading.Tasks;
using KooliProjekt.Application.Features.Public;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers;

public class PublicController : ApiControllerBase
{
    private readonly IMediator _mediator;

    public PublicController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("products")]
    [AllowAnonymous]
    public async Task<IActionResult> Products([FromQuery] GetPublicProductsQuery query) => Result(await _mediator.Send(query));

    [HttpGet("product-categories")]
    [AllowAnonymous]
    public async Task<IActionResult> ProductCategories([FromQuery] GetPublicProductCategoriesQuery query) => Result(await _mediator.Send(query));

    [HttpGet("profile")]
    [Authorize]
    public async Task<IActionResult> Profile() => Result(await _mediator.Send(new GetMyProfileQuery()));

    [HttpPut("profile")]
    [Authorize]
    public async Task<IActionResult> UpdateProfile(UpdateMyProfileCommand command) => Result(await _mediator.Send(command));

    [HttpGet("cart")]
    [Authorize]
    public async Task<IActionResult> Cart() => Result(await _mediator.Send(new GetMyCartQuery()));

    [HttpPost("cart/items")]
    [Authorize]
    public async Task<IActionResult> AddToCart(AddProductToCartCommand command) => Result(await _mediator.Send(command));

    [HttpPut("cart/items/{itemId:int}")]
    [Authorize]
    public async Task<IActionResult> UpdateCartItem(int itemId, UpdateCartItemCommand command)
    {
        command.ItemId = itemId;
        return Result(await _mediator.Send(command));
    }

    [HttpDelete("cart/items/{itemId:int}")]
    [Authorize]
    public async Task<IActionResult> RemoveCartItem(int itemId) => Result(await _mediator.Send(new RemoveCartItemCommand { ItemId = itemId }));

    [HttpPost("cart/checkout")]
    [Authorize]
    public async Task<IActionResult> Checkout() => Result(await _mediator.Send(new CheckoutCartCommand()));

    [HttpGet("orders")]
    [Authorize]
    public async Task<IActionResult> Orders([FromQuery] GetMyOrdersQuery query) => Result(await _mediator.Send(query));

    [HttpGet("orders/{orderId:int}")]
    [Authorize]
    public async Task<IActionResult> OrderDetail(int orderId) => Result(await _mediator.Send(new GetMyOrderDetailQuery { OrderId = orderId }));
}
