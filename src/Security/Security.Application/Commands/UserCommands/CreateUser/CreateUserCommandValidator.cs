namespace Security.Application.Commands.UserCommands.CreateUser;
public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        _ = RuleFor(x => x.UserName).NotEmpty();
        _ = RuleFor(x => x.FirstName).NotEmpty().MaximumLength(30);
        _ = RuleFor(x => x.MiddleName).MaximumLength(30);
        _ = RuleFor(x => x.LastName).NotEmpty().MaximumLength(30);
        _ = RuleFor(x => x.Contact).MaximumLength(256);
        _ = RuleFor(x => x.Email).NotEmpty().EmailAddress();
        _ = RuleFor(x => x.Roles).NotNull().NotEmpty();
    }
}
