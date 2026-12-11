using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.productscategory;

public class DeleteProductCategoryCommandHandler : IRequestHandler<DeleteProductCategoryCommand, OperationResult>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteProductCategoryCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<OperationResult> Handle(DeleteProductCategoryCommand request, CancellationToken cancellationToken)
    {
        var result = new OperationResult();
        var category = await _unitOfWork.ProductCategories.GetByIdAsync(request.Id, cancellationToken);
        if (category == null)
        {
            return result.AddError("Product category not found.");
        }

        if (await _unitOfWork.Products.Query.AnyAsync(product => product.productCategoryId == request.Id, cancellationToken))
        {
            return result.AddError("Product category cannot be deleted while products reference it.");
        }

        _unitOfWork.ProductCategories.Remove(category);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return result;
    }
}
