using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public;

public class GetPublicProductsQuery : IRequest<OperationResult<IList<ProductDto>>> { }

public class GetPublicProductsQueryHandler : IRequestHandler<GetPublicProductsQuery, OperationResult<IList<ProductDto>>>
{
    private readonly ApplicationDbContext _context;

    public GetPublicProductsQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<OperationResult<IList<ProductDto>>> Handle(GetPublicProductsQuery request, CancellationToken cancellationToken)
    {
        var products = await _context.Products.AsNoTracking().OrderBy(product => product.id)
            .Select(product => new ProductDto
            {
                Id = product.id,
                Name = product.Name,
                Description = product.description,
                Price = product.price,
                ProductCategoryId = product.productCategoryId
            })
            .ToListAsync(cancellationToken);

        return OperationResult<IList<ProductDto>>.Success(products);
    }
}

public class GetPublicProductCategoriesQuery : IRequest<OperationResult<IList<ProductCategoryDto>>> { }

public class GetPublicProductCategoriesQueryHandler : IRequestHandler<GetPublicProductCategoriesQuery, OperationResult<IList<ProductCategoryDto>>>
{
    private readonly ApplicationDbContext _context;

    public GetPublicProductCategoriesQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<OperationResult<IList<ProductCategoryDto>>> Handle(GetPublicProductCategoriesQuery request, CancellationToken cancellationToken)
    {
        var categories = await _context.ProductCategories.AsNoTracking().OrderBy(category => category.Id)
            .Select(category => new ProductCategoryDto { Id = category.Id, Name = category.Name })
            .ToListAsync(cancellationToken);

        return OperationResult<IList<ProductCategoryDto>>.Success(categories);
    }
}
