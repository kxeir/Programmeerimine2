using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.orderlines;

public class DeleteOrderLineCommandHandler : IRequestHandler<DeleteOrderLineCommand, OperationResult>
{
    private readonly ApplicationDbContext _dbContext;

    public DeleteOrderLineCommandHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<OperationResult> Handle(DeleteOrderLineCommand request, CancellationToken cancellationToken)
    {
        var result = new OperationResult();
        var orderLine = await _dbContext.OrderLines.FindAsync(new object[] { request.Id }, cancellationToken);
        if (orderLine == null) return result.AddError("Order line not found.");

        _dbContext.OrderLines.Remove(orderLine);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return result;
    }
}
