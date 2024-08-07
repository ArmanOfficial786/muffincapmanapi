namespace Security.Application.Commands.UserCommands.UpdateUser;
public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        _ = RuleFor(x => x.Id).NotEmpty();
        _ = RuleFor(x => x.UserName).NotEmpty();
        _ = RuleFor(x => x.FirstName).NotEmpty().MaximumLength(30);
        _ = RuleFor(x => x.MiddleName).MaximumLength(30);
        _ = RuleFor(x => x.LastName).NotEmpty().MaximumLength(30);
        _ = RuleFor(x => x.Contact).MaximumLength(256);
        _ = RuleFor(x => x.Email).NotEmpty().EmailAddress();
        _ = RuleFor(x => x.Roles).NotNull().NotEmpty();
    }
}
