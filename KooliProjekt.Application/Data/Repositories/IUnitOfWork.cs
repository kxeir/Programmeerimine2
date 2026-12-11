using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Data.Repositories;

public interface IUnitOfWork
{
    IProductRepository Products { get; }
    IProductCategoryRepository ProductCategories { get; }
    IOrderRepository Orders { get; }
    IOrderLineRepository OrderLines { get; }
    IUserRepository Users { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
