using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.products
{
    public class SaveProductCommandHandler : IRequestHandler<SaveProductCommand, OperationResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveProductCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult> Handle(SaveProductCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            Product product;

            if (request.Id == 0)
            {
                product = new Product();
                await _unitOfWork.Products.AddAsync(product, cancellationToken);
            }
            else
            {
                product = await _unitOfWork.Products.GetByIdAsync(request.Id, cancellationToken);
                if (product == null)
                {
                    return result.AddError("Toodet ei leitud.");
                }
            }

            product.Name = request.Name;
            product.description = request.Description;
            product.price = request.Price;
            product.productCategoryId = request.ProductCategoryId;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}