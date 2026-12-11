using FluentValidation;

namespace KooliProjekt.Application.Features.orderlines;

public class SaveOrderLineCommandValidator : AbstractValidator<SaveOrderLineCommand>
{
    public SaveOrderLineCommandValidator()
    {
        RuleFor(command => command.Id).GreaterThanOrEqualTo(0);
        RuleFor(command => command.Price).InclusiveBetween(0.01m, 10000.00m);
        RuleFor(command => command.Quantity).InclusiveBetween(1, 1000);
        RuleFor(command => command.ProductId).GreaterThan(0);
        RuleFor(command => command.OrderId).GreaterThan(0);
    }
}
