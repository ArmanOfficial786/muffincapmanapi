namespace OpenEnd.Application.Commands.CustomerUserCommands.UpdateCustomerUser;
public class UpdateCustomerUserCommandValidator : AbstractValidator<UpdateCustomerUserCommand>
{
    public UpdateCustomerUserCommandValidator()
    {
        _ = RuleFor(x => x.Id).NotEmpty();
        _ = RuleFor(x => x.UserName).NotEmpty();
        _ = RuleFor(x => x.Password).NotEmpty();
    }
}
