using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories;

public class OrderRepository : BaseRepository<Order>, IOrderRepository
{
    public OrderRepository(ApplicationDbContext context) : base(context)
    {
    }

    public override IQueryable<Order> Query => base.Query
        .Include(order => order.User)
        .Include(order => order.OrderLines)
            .ThenInclude(orderLine => orderLine.Product);
}
