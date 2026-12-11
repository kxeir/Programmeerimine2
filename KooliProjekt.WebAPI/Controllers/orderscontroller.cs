using System.Threading.Tasks;
using KooliProjekt.Application.Features.Orders;
using KooliProjekt.Application.Features.orders;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers
{
    public class orderscontroller : AdminApiBaseController
    {
        private readonly IMediator _mediator;

        public orderscontroller(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> List([FromQuery] GetOrderListQuery query)
        {
            var result = await _mediator.Send(query);
            if (result == null || result.Value == null)
            {
                return NotFound();
            }

            return Result(result);
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] SaveOrderCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteOrderCommand { Id = id });
            return Result(result);
        }
    }
}
