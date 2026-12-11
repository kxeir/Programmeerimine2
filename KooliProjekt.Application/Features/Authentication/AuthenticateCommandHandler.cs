using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Authentication.Jwt;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Authentication;

public class AuthenticateCommandHandler : IRequestHandler<AuthenticateCommand, OperationResult<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly JwtTokenBuilder _tokenBuilder;

    public AuthenticateCommandHandler(IUnitOfWork unitOfWork, JwtTokenBuilder tokenBuilder)
    {
        _unitOfWork = unitOfWork;
        _tokenBuilder = tokenBuilder;
    }

    public async Task<OperationResult<string>> Handle(
        AuthenticateCommand request,
        CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.Query
            .AsNoTracking()
            .SingleOrDefaultAsync(u => u.UserName == request.UserName, cancellationToken);

        if (user == null || !PasswordHelper.Verify(request.Password, user.password))
        {
            return new OperationResult<string>().AddError("Invalid username or password.");
        }

        return OperationResult<string>.Success(_tokenBuilder.GenerateToken(user));
    }
}
