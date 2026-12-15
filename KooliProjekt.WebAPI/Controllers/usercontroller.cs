using KooliProjekt.Application.Features.users;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace KooliProjekt.WebAPI.Controllers
{
    public class usercontroller : AdminApiBaseController
    {
        private readonly IMediator _mediator;

        public usercontroller(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> List([FromQuery] UserListQuery query)
        {
            return Result(await _mediator.Send(query));
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] SaveUserCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteUserCommand { Id = id });
            return Result(result);
        }
    }
}
