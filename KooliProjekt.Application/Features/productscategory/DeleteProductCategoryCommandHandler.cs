using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.productscategory;

public class DeleteProductCategoryCommandHandler : IRequestHandler<DeleteProductCategoryCommand, OperationResult>
{
    private readonly ApplicationDbContext _dbContext;

    public DeleteProductCategoryCommandHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<OperationResult> Handle(DeleteProductCategoryCommand request, CancellationToken cancellationToken)
    {
        var result = new OperationResult();
        var category = await _dbContext.ProductCategories.FindAsync(new object[] { request.Id }, cancellationToken);
        if (category == null) return result.AddError("Product category not found.");
        if (await _dbContext.Products.AnyAsync(product => product.productCategoryId == request.Id, cancellationToken))
        {
            return result.AddError("Product category cannot be deleted while products reference it.");
        }

        _dbContext.ProductCategories.Remove(category);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return result;
    }
}
