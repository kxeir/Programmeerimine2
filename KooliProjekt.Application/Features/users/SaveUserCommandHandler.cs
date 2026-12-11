using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.users;

public class SaveUserCommandHandler : IRequestHandler<SaveUserCommand, OperationResult>
{
    private readonly IUnitOfWork _unitOfWork;

    public SaveUserCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<OperationResult> Handle(SaveUserCommand request, CancellationToken cancellationToken)
    {
        var result = new OperationResult();
        User user;

        if (request.Id == 0)
        {
            user = new User();
        }
        else if (request.Id < 0)
        {
            return result.AddError("User not found.");
        }
        else
        {
            user = await _unitOfWork.Users.GetByIdAsync(request.Id, cancellationToken);
            if (user == null)
            {
                return result.AddError("User not found.");
            }
        }

        if (await _unitOfWork.Users.Query.AnyAsync(existingUser =>
                existingUser.UserName == request.UserName && existingUser.id != request.Id,
                cancellationToken))
        {
            return result.AddPropertyError(nameof(request.UserName), "Username is already in use.");
        }

        if (request.Id == 0)
        {
            await _unitOfWork.Users.AddAsync(user, cancellationToken);
        }

        user.firsName = request.FirstName;
        user.lastName = request.LastName;
        user.email = request.Email;
        user.phoneNumber = request.PhoneNumber;
        user.address = request.Address;
        user.UserName = request.UserName;
        user.IsAdmin = request.IsAdmin;

        if (request.Id == 0 || !string.IsNullOrEmpty(request.Password))
        {
            user.password = PasswordHelper.Hash(request.Password);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return result;
    }
}
