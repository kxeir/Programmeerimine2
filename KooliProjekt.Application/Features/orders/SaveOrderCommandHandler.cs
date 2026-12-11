using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.orders;

public class SaveOrderCommandHandler : IRequestHandler<SaveOrderCommand, OperationResult>
{
    private readonly ApplicationDbContext _dbContext;

    public SaveOrderCommandHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<OperationResult> Handle(SaveOrderCommand request, CancellationToken cancellationToken)
    {
        var result = new OperationResult();
        Order order;

        if (request.Id == 0)
        {
            order = new Order();
        }
        else if (request.Id < 0)
        {
            return result.AddError("Order not found.");
        }
        else
        {
            order = await _dbContext.Orders.FindAsync(new object[] { request.Id }, cancellationToken);
            if (order == null) return result.AddError("Order not found.");
        }

        if (!await _dbContext.Users.AnyAsync(user => user.id == request.UserId, cancellationToken))
        {
            return result.AddError("User not found.");
        }

        if (request.Id == 0)
        {
            _dbContext.Orders.Add(order);
        }

        order.OrderDate = request.OrderDate;
        order.OrderState = request.OrderState;
        order.UserId = request.UserId;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return result;
    }
}
