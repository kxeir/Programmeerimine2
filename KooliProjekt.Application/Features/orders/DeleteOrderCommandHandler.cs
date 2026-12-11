using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.orders;

public class DeleteOrderCommandHandler : IRequestHandler<DeleteOrderCommand, OperationResult>
{
    private readonly ApplicationDbContext _dbContext;

    public DeleteOrderCommandHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<OperationResult> Handle(DeleteOrderCommand request, CancellationToken cancellationToken)
    {
        var result = new OperationResult();
        var order = await _dbContext.Orders.FindAsync(new object[] { request.Id }, cancellationToken);
        if (order == null) return result.AddError("Order not found.");
        if (await _dbContext.OrderLines.AnyAsync(orderLine => orderLine.OrderId == request.Id, cancellationToken))
        {
            return result.AddError("Order cannot be deleted while it contains order lines.");
        }

        _dbContext.Orders.Remove(order);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return result;
    }
}
