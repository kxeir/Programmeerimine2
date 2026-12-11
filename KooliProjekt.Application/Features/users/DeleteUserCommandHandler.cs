using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.users;

public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, OperationResult>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteUserCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<OperationResult> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var result = new OperationResult();
        var user = await _unitOfWork.Users.GetByIdAsync(request.Id, cancellationToken);
        if (user == null)
        {
            return result.AddError("User not found.");
        }

        if (await _unitOfWork.Orders.Query.AnyAsync(order => order.UserId == request.Id, cancellationToken))
        {
            return result.AddError("User cannot be deleted while orders reference the user.");
        }

        _unitOfWork.Users.Remove(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return result;
    }
}
