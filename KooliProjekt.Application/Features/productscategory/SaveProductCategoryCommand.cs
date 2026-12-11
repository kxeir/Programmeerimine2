using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.productscategory;

public class SaveProductCategoryCommand : IRequest<OperationResult>, ITransactional
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
