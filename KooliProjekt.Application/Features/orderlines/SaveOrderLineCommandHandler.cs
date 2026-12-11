using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.orderlines;

public class SaveOrderLineCommandHandler : IRequestHandler<SaveOrderLineCommand, OperationResult>
{
    private readonly ApplicationDbContext _dbContext;

    public SaveOrderLineCommandHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<OperationResult> Handle(SaveOrderLineCommand request, CancellationToken cancellationToken)
    {
        var result = new OperationResult();
        OrderLine orderLine;

        if (request.Id == 0)
        {
            orderLine = new OrderLine();
        }
        else if (request.Id < 0)
        {
            return result.AddError("Order line not found.");
        }
        else
        {
            orderLine = await _dbContext.OrderLines.FindAsync(new object[] { request.Id }, cancellationToken);
            if (orderLine == null) return result.AddError("Order line not found.");
        }

        if (!await _dbContext.Products.AnyAsync(product => product.id == request.ProductId, cancellationToken))
        {
            return result.AddError("Product not found.");
        }
        if (!await _dbContext.Orders.AnyAsync(order => order.Id == request.OrderId, cancellationToken))
        {
            return result.AddError("Order not found.");
        }

        if (request.Id == 0)
        {
            _dbContext.OrderLines.Add(orderLine);
        }

        orderLine.Price = request.Price;
        orderLine.Quantity = request.Quantity;
        orderLine.ProductId = request.ProductId;
        orderLine.OrderId = request.OrderId;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return result;
    }
}
