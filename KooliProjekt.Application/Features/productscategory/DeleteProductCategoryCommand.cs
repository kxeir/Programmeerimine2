using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.productscategory;

public class DeleteProductCategoryCommand : IRequest<OperationResult>, ITransactional
{
    public int Id { get; set; }
}
