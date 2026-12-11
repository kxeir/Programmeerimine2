using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.orders;

public class SaveOrderCommandHandler : IRequestHandler<SaveOrderCommand, OperationResult>
{
    private readonly IUnitOfWork _unitOfWork;

    public SaveOrderCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<OperationResult> Handle(SaveOrderCommand request, CancellationToken cancellationToken)
    {
        var result = new OperationResult();
        if (!await _unitOfWork.Users.Query.AnyAsync(user => user.id == request.UserId, cancellationToken))
        {
            return result.AddError("User not found.");
        }

        Order order;
        if (request.Id == 0)
        {
            order = new Order();
            await _unitOfWork.Orders.AddAsync(order, cancellationToken);
        }
        else if (request.Id < 0)
        {
            return result.AddError("Order not found.");
        }
        else
        {
            order = await _unitOfWork.Orders.GetByIdAsync(request.Id, cancellationToken);
            if (order == null)
            {
                return result.AddError("Order not found.");
            }
        }

        order.OrderDate = request.OrderDate;
        order.OrderState = request.OrderState;
        order.UserId = request.UserId;
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return result;
    }
}
