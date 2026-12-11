using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public;

public class GetPublicProductsQuery : IRequest<OperationResult<IList<ProductDto>>> { }

public class GetPublicProductsQueryHandler : IRequestHandler<GetPublicProductsQuery, OperationResult<IList<ProductDto>>>
{
    private readonly IProductRepository _productRepository;

    public GetPublicProductsQueryHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<OperationResult<IList<ProductDto>>> Handle(GetPublicProductsQuery request, CancellationToken cancellationToken)
    {
        var products = await _productRepository.Query.AsNoTracking().OrderBy(p => p.id)
            .Select(p => new ProductDto { Id = p.id, Name = p.Name, Description = p.description, Price = p.price, ProductCategoryId = p.productCategoryId })
            .ToListAsync(cancellationToken);
        return OperationResult<IList<ProductDto>>.Success(products);
    }
}

public class GetPublicProductCategoriesQuery : IRequest<OperationResult<IList<ProductCategoryDto>>> { }

public class GetPublicProductCategoriesQueryHandler : IRequestHandler<GetPublicProductCategoriesQuery, OperationResult<IList<ProductCategoryDto>>>
{
    private readonly IProductCategoryRepository _productCategoryRepository;

    public GetPublicProductCategoriesQueryHandler(IProductCategoryRepository productCategoryRepository)
    {
        _productCategoryRepository = productCategoryRepository;
    }

    public async Task<OperationResult<IList<ProductCategoryDto>>> Handle(GetPublicProductCategoriesQuery request, CancellationToken cancellationToken)
    {
        var categories = await _productCategoryRepository.Query.AsNoTracking().OrderBy(c => c.Id)
            .Select(c => new ProductCategoryDto { Id = c.Id, Name = c.Name })
            .ToListAsync(cancellationToken);
        return OperationResult<IList<ProductCategoryDto>>.Success(categories);
    }
}
