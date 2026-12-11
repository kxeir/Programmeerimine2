using System;
using System.ComponentModel.DataAnnotations;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.products;

public class GetProductListQuery : IRequest<OperationResult<PagedResult<ProductDto>>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int? Id { get; set; }
    [DisplayFormat(ConvertEmptyStringToNull = false)]
    public string Search { get; set; }
    [DisplayFormat(ConvertEmptyStringToNull = false)]
    public string Name { get; set; }
    [DisplayFormat(ConvertEmptyStringToNull = false)]
    public string Description { get; set; }
    public int? ProductCategoryId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public bool? HasDescription { get; set; }
}