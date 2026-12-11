using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.orderlines;

public class DeleteOrderLineCommandHandler : IRequestHandler<DeleteOrderLineCommand, OperationResult>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteOrderLineCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<OperationResult> Handle(DeleteOrderLineCommand request, CancellationToken cancellationToken)
    {
        var result = new OperationResult();
        var orderLine = await _unitOfWork.OrderLines.GetByIdAsync(request.Id, cancellationToken);
        if (orderLine == null)
        {
            return result.AddError("Order line not found.");
        }

        _unitOfWork.OrderLines.Remove(orderLine);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return result;
    }
}
