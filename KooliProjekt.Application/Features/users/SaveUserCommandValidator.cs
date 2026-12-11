using FluentValidation;

namespace KooliProjekt.Application.Features.users;

public class SaveUserCommandValidator : AbstractValidator<SaveUserCommand>
{
    public SaveUserCommandValidator()
    {
        RuleFor(command => command.Id).GreaterThanOrEqualTo(0);
        RuleFor(command => command.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(command => command.LastName).NotEmpty().MaximumLength(100);
        RuleFor(command => command.Email).NotEmpty().EmailAddress();
        RuleFor(command => command.PhoneNumber).NotEmpty().MaximumLength(20);
        RuleFor(command => command.Address).MaximumLength(200);
        RuleFor(command => command.UserName).NotEmpty().MinimumLength(3).MaximumLength(50);
        RuleFor(command => command.Password)
            .NotEmpty().Must(password => !string.IsNullOrWhiteSpace(password))
            .WithMessage("Password must not be blank.")
            .MinimumLength(6).MaximumLength(200)
            .When(command => command.Id == 0);
        RuleFor(command => command.Password)
            .MinimumLength(6).MaximumLength(200)
            .Must(password => !string.IsNullOrWhiteSpace(password))
            .WithMessage("Password must not be blank.")
            .When(command => command.Id > 0 && !string.IsNullOrEmpty(command.Password));
    }
}
