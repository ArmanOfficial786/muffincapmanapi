namespace OpenEnd.Application.Commands.CustomerUserCommands.UpdateCustomerUser;
public class UpdateCustomerUserCommandValidator : AbstractValidator<UpdateCustomerUserCommand>
{
    public UpdateCustomerUserCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.UserName).NotEmpty();
        RuleFor(x => x.Password).NotEmpty();
    }
}
