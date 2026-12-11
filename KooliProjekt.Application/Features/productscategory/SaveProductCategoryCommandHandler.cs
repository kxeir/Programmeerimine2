using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.productscategory;

public class SaveProductCategoryCommandHandler : IRequestHandler<SaveProductCategoryCommand, OperationResult>
{
    private readonly IUnitOfWork _unitOfWork;

    public SaveProductCategoryCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<OperationResult> Handle(SaveProductCategoryCommand request, CancellationToken cancellationToken)
    {
        var result = new OperationResult();
        ProductCategory category;

        if (request.Id == 0)
        {
            category = new ProductCategory();
            await _unitOfWork.ProductCategories.AddAsync(category, cancellationToken);
        }
        else if (request.Id < 0)
        {
            return result.AddError("Product category not found.");
        }
        else
        {
            category = await _unitOfWork.ProductCategories.GetByIdAsync(request.Id, cancellationToken);
            if (category == null)
            {
                return result.AddError("Product category not found.");
            }
        }

        category.Name = request.Name;
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return result;
    }
}
