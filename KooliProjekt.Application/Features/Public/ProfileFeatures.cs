using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public;

public class GetMyProfileQuery : IRequest<OperationResult<UserDto>> { }

public class GetMyProfileQueryHandler : IRequestHandler<GetMyProfileQuery, OperationResult<UserDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserProvider _userProvider;

    public GetMyProfileQueryHandler(IUnitOfWork unitOfWork, IUserProvider userProvider)
    {
        _unitOfWork = unitOfWork;
        _userProvider = userProvider;
    }

    public async Task<OperationResult<UserDto>> Handle(GetMyProfileQuery request, CancellationToken cancellationToken)
    {
        var userId = CurrentUser.GetId(_userProvider);
        if (!userId.HasValue)
            return OperationResult<UserDto>.NotFound("Current user was not found.");

        var user = await _unitOfWork.Users.Query.AsNoTracking().SingleOrDefaultAsync(u => u.id == userId.Value, cancellationToken);
        return user == null ? OperationResult<UserDto>.NotFound("Current user was not found.") : OperationResult<UserDto>.Success(PublicMapping.ToUserDto(user));
    }
}

public class UpdateMyProfileCommand : IRequest<OperationResult<UserDto>>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
}

public class UpdateMyProfileCommandHandler : IRequestHandler<UpdateMyProfileCommand, OperationResult<UserDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserProvider _userProvider;

    public UpdateMyProfileCommandHandler(IUnitOfWork unitOfWork, IUserProvider userProvider)
    {
        _unitOfWork = unitOfWork;
        _userProvider = userProvider;
    }

    public async Task<OperationResult<UserDto>> Handle(UpdateMyProfileCommand request, CancellationToken cancellationToken)
    {
        var userId = CurrentUser.GetId(_userProvider);
        if (!userId.HasValue)
            return OperationResult<UserDto>.NotFound("Current user was not found.");

        var user = await _unitOfWork.Users.Query.SingleOrDefaultAsync(u => u.id == userId.Value, cancellationToken);
        if (user == null)
            return OperationResult<UserDto>.NotFound("Current user was not found.");

        if (!string.IsNullOrWhiteSpace(request.FirstName)) user.firsName = request.FirstName;
        if (!string.IsNullOrWhiteSpace(request.LastName)) user.lastName = request.LastName;
        if (!string.IsNullOrWhiteSpace(request.Email)) user.email = request.Email;
        if (!string.IsNullOrWhiteSpace(request.PhoneNumber)) user.phoneNumber = request.PhoneNumber;
        user.address = request.Address ?? string.Empty;
        if (!string.IsNullOrWhiteSpace(request.UserName) && request.UserName != user.UserName && await _unitOfWork.Users.Query.AnyAsync(u => u.UserName == request.UserName && u.id != user.id, cancellationToken))
            return new OperationResult<UserDto>().AddError("That username is already in use.");
        if (!string.IsNullOrWhiteSpace(request.UserName)) user.UserName = request.UserName;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return OperationResult<UserDto>.Success(PublicMapping.ToUserDto(user));
    }
}
