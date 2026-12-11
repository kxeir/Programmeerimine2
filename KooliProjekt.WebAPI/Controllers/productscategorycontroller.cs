using System.Threading.Tasks;
using KooliProjekt.Application.Features.ProductCategories;
using KooliProjekt.Application.Features.productscategory;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers
{
    public class productscategorycontroller : AdminApiBaseController
    {
        private readonly IMediator _mediator;

        public productscategorycontroller(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> List([FromQuery] GetProductCategoryListQuery query)
        {
            var result = await _mediator.Send(query);
            if (result == null || result.Value == null)
            {
                return NotFound();
            }

            return Result(result);
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] SaveProductCategoryCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteProductCategoryCommand { Id = id });
            return Result(result);
        }
    }
}
