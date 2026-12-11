using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories;

public class OrderLineRepository : BaseRepository<OrderLine>, IOrderLineRepository
{
    public OrderLineRepository(ApplicationDbContext context) : base(context)
    {
    }

    public override IQueryable<OrderLine> Query => base.Query
        .Include(orderLine => orderLine.Product)
        .Include(orderLine => orderLine.Order);
}
