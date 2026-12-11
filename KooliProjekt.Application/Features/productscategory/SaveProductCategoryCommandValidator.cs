using FluentValidation;

namespace KooliProjekt.Application.Features.productscategory;

public class SaveProductCategoryCommandValidator : AbstractValidator<SaveProductCategoryCommand>
{
    public SaveProductCategoryCommandValidator()
    {
        RuleFor(command => command.Id).GreaterThanOrEqualTo(0);
        RuleFor(command => command.Name).NotEmpty().MaximumLength(100);
    }
}
