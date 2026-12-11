using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.users;

public class SaveUserCommandHandler : IRequestHandler<SaveUserCommand, OperationResult>
{
    private readonly ApplicationDbContext _dbContext;

    public SaveUserCommandHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<OperationResult> Handle(SaveUserCommand request, CancellationToken cancellationToken)
    {
        var result = new OperationResult();
        if ((request.Id == 0 || !string.IsNullOrEmpty(request.Password)) &&
            string.IsNullOrWhiteSpace(request.Password))
        {
            return result.AddPropertyError(nameof(request.Password), "Password must not be blank.");
        }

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
            user = await _dbContext.Users.FindAsync(new object[] { request.Id }, cancellationToken);
            if (user == null) return result.AddError("User not found.");
        }

        if (await _dbContext.Users.AnyAsync(existingUser =>
                existingUser.UserName == request.UserName && existingUser.id != request.Id,
                cancellationToken))
        {
            return result.AddPropertyError(nameof(request.UserName), "Username is already in use.");
        }

        if (request.Id == 0) _dbContext.Users.Add(user);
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

        await _dbContext.SaveChangesAsync(cancellationToken);
        return result;
    }
}
