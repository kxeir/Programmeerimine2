using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Data.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public UnitOfWork(
        ApplicationDbContext context,
        IProductRepository products,
        IProductCategoryRepository productCategories,
        IOrderRepository orders,
        IOrderLineRepository orderLines,
        IUserRepository users)
    {
        _context = context;
        Products = products;
        ProductCategories = productCategories;
        Orders = orders;
        OrderLines = orderLines;
        Users = users;
    }

    public IProductRepository Products { get; }
    public IProductCategoryRepository ProductCategories { get; }
    public IOrderRepository Orders { get; }
    public IOrderLineRepository OrderLines { get; }
    public IUserRepository Users { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
