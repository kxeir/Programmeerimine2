using System.Threading.Tasks;
using KooliProjekt.Application.Features.orderlines;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers
{
    public class orderlinescontroller : AdminApiBaseController
    {
        private readonly IMediator _mediator;

        public orderlinescontroller(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> List([FromQuery] OrderLineListQuery query)
        {
            var result = await _mediator.Send(query);
            if (result == null || result.Value == null)
            {
                return NotFound();
            }

            return Result(result);
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] SaveOrderLineCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteOrderLineCommand { Id = id });
            return Result(result);
        }
    }
}
