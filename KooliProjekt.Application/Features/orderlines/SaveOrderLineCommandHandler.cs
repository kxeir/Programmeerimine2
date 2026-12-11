using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.orderlines;

public class SaveOrderLineCommandHandler : IRequestHandler<SaveOrderLineCommand, OperationResult>
{
    private readonly IUnitOfWork _unitOfWork;

    public SaveOrderLineCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<OperationResult> Handle(SaveOrderLineCommand request, CancellationToken cancellationToken)
    {
        var result = new OperationResult();
        if (!await _unitOfWork.Products.Query.AnyAsync(product => product.id == request.ProductId, cancellationToken))
        {
            return result.AddError("Product not found.");
        }

        if (!await _unitOfWork.Orders.Query.AnyAsync(order => order.Id == request.OrderId, cancellationToken))
        {
            return result.AddError("Order not found.");
        }

        OrderLine orderLine;
        if (request.Id == 0)
        {
            orderLine = new OrderLine();
            await _unitOfWork.OrderLines.AddAsync(orderLine, cancellationToken);
        }
        else if (request.Id < 0)
        {
            return result.AddError("Order line not found.");
        }
        else
        {
            orderLine = await _unitOfWork.OrderLines.GetByIdAsync(request.Id, cancellationToken);
            if (orderLine == null)
            {
                return result.AddError("Order line not found.");
            }
        }

        orderLine.Price = request.Price;
        orderLine.Quantity = request.Quantity;
        orderLine.ProductId = request.ProductId;
        orderLine.OrderId = request.OrderId;
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return result;
    }
}
