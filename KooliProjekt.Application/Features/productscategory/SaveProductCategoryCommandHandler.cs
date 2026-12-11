using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.productscategory;

public class SaveProductCategoryCommandHandler : IRequestHandler<SaveProductCategoryCommand, OperationResult>
{
    private readonly ApplicationDbContext _dbContext;

    public SaveProductCategoryCommandHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<OperationResult> Handle(SaveProductCategoryCommand request, CancellationToken cancellationToken)
    {
        var result = new OperationResult();
        ProductCategory category;

        if (request.Id == 0)
        {
            category = new ProductCategory();
            _dbContext.ProductCategories.Add(category);
        }
        else if (request.Id < 0)
        {
            return result.AddError("Product category not found.");
        }
        else
        {
            category = await _dbContext.ProductCategories.FindAsync(new object[] { request.Id }, cancellationToken);
            if (category == null) return result.AddError("Product category not found.");
        }

        category.Name = request.Name;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return result;
    }
}
