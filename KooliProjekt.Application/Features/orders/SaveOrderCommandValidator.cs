using System;
using FluentValidation;

namespace KooliProjekt.Application.Features.orders;

public class SaveOrderCommandValidator : AbstractValidator<SaveOrderCommand>
{
    public SaveOrderCommandValidator()
    {
        RuleFor(command => command.Id).GreaterThanOrEqualTo(0);
        RuleFor(command => command.OrderDate).GreaterThan(DateTime.MinValue);
        RuleFor(command => command.OrderState).NotEmpty().MaximumLength(50);
        RuleFor(command => command.UserId).GreaterThan(0);
    }
}
