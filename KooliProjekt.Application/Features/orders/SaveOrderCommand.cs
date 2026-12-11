using System;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.orders;

public class SaveOrderCommand : IRequest<OperationResult>, ITransactional
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.Now;
    public string OrderState { get; set; } = "pending";
    public int UserId { get; set; }
}
