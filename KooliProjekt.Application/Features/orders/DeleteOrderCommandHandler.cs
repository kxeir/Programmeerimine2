using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.orders;

public class DeleteOrderCommandHandler : IRequestHandler<DeleteOrderCommand, OperationResult>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteOrderCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<OperationResult> Handle(DeleteOrderCommand request, CancellationToken cancellationToken)
    {
        var result = new OperationResult();
        var order = await _unitOfWork.Orders.GetByIdAsync(request.Id, cancellationToken);
        if (order == null)
        {
            return result.AddError("Order not found.");
        }

        if (await _unitOfWork.OrderLines.Query.AnyAsync(orderLine => orderLine.OrderId == request.Id, cancellationToken))
        {
            return result.AddError("Order cannot be deleted while it contains order lines.");
        }

        _unitOfWork.Orders.Remove(order);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return result;
    }
}
