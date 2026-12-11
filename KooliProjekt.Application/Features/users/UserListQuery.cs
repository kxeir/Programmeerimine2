using System;
using System.ComponentModel.DataAnnotations;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.users;

public class UserListQuery : IRequest<OperationResult<PagedResult<UserDto>>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int? Id { get; set; }
    [DisplayFormat(ConvertEmptyStringToNull = false)]
    public string Search { get; set; }
    [DisplayFormat(ConvertEmptyStringToNull = false)]
    public string FirstName { get; set; }
    [DisplayFormat(ConvertEmptyStringToNull = false)]
    public string LastName { get; set; }
    [DisplayFormat(ConvertEmptyStringToNull = false)]
    public string Email { get; set; }
    [DisplayFormat(ConvertEmptyStringToNull = false)]
    public string PhoneNumber { get; set; }
    [DisplayFormat(ConvertEmptyStringToNull = false)]
    public string Address { get; set; }
    [DisplayFormat(ConvertEmptyStringToNull = false)]
    public string UserName { get; set; }
    public bool? IsAdmin { get; set; }
    public bool? HasAddress { get; set; }
    public bool? HasOrders { get; set; }
}
