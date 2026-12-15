using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.users;

public class UserListQueryHandler : IRequestHandler<UserListQuery, OperationResult<PagedResult<UserDto>>>
{
    private readonly ApplicationDbContext _context;

    public UserListQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<OperationResult<PagedResult<UserDto>>> Handle(
        UserListQuery request,
        CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize < 1 ? 10 : request.PageSize;
        if (request.Id <= 0 ||
            IsEmptyFilter(request.Search) || IsEmptyFilter(request.FirstName) || IsEmptyFilter(request.LastName) ||
            IsEmptyFilter(request.Email) || IsEmptyFilter(request.PhoneNumber) || IsEmptyFilter(request.Address) ||
            IsEmptyFilter(request.UserName) || (request.HasAddress == false && request.Address != null))
        {
            return OperationResult<PagedResult<UserDto>>.Success(PagedResult<UserDto>.Empty(page, pageSize));
        }

        var query = _context.Users.AsNoTracking();
        if (request.Id.HasValue)
        {
            query = query.Where(user => user.id == request.Id.Value);
        }
        if (request.Search != null)
        {
            var search = request.Search.Trim();
            query = query.Where(user => user.firsName.Contains(search) || user.lastName.Contains(search) ||
                user.email.Contains(search) || user.phoneNumber.Contains(search) ||
                (user.address != null && user.address.Contains(search)) ||
                user.UserName.Contains(search));
        }
        if (request.FirstName != null)
        {
            var firstName = request.FirstName.Trim();
            query = query.Where(user => user.firsName.Contains(firstName));
        }
        if (request.LastName != null)
        {
            var lastName = request.LastName.Trim();
            query = query.Where(user => user.lastName.Contains(lastName));
        }
        if (request.Email != null)
        {
            var email = request.Email.Trim();
            query = query.Where(user => user.email == email);
        }
        if (request.PhoneNumber != null)
        {
            var phoneNumber = request.PhoneNumber.Trim();
            query = query.Where(user => user.phoneNumber.Contains(phoneNumber));
        }
        if (request.Address != null)
        {
            var address = request.Address.Trim();
            query = query.Where(user => user.address != null && user.address.Contains(address));
        }
        if (request.UserName != null)
        {
            var userName = request.UserName.Trim();
            query = query.Where(user => user.UserName == userName);
        }
        if (request.IsAdmin.HasValue)
        {
            query = query.Where(user => user.IsAdmin == request.IsAdmin.Value);
        }
        if (request.HasAddress.HasValue)
        {
            query = request.HasAddress.Value
                ? query.Where(user => user.address != null && user.address.Trim() != string.Empty)
                : query.Where(user => user.address == null || user.address.Trim() == string.Empty);
        }
        if (request.HasOrders.HasValue)
        {
            query = request.HasOrders.Value
                ? query.Where(user => user.orders.Any())
                : query.Where(user => !user.orders.Any());
        }

        var totalCount = await query.CountAsync(cancellationToken);
        if (totalCount == 0)
        {
            return OperationResult<PagedResult<UserDto>>.Success(PagedResult<UserDto>.Empty(page, pageSize));
        }

        var items = await query
            .OrderBy(u => u.id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new UserDto
            {
                Id = u.id,
                FirstName = u.firsName,
                LastName = u.lastName,
                Email = u.email,
                PhoneNumber = u.phoneNumber,
                Address = u.address,
                UserName = u.UserName,
                IsAdmin = u.IsAdmin
            })
            .ToListAsync(cancellationToken);

        var result = new PagedResult<UserDto>
        {
            Results = items,
            CurrentPage = page,
            PageCount = (int)Math.Ceiling((double)totalCount / pageSize),
            PageSize = pageSize,
            RowCount = totalCount
        };

        return OperationResult<PagedResult<UserDto>>.Success(result);
    }

    private static bool IsEmptyFilter(string value)
    {
        return value != null && string.IsNullOrWhiteSpace(value);
    }
}
