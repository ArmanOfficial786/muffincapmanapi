namespace Security.Application.Commands.CompanyRoleCommands.CreateCompanyRole;
public class CreateCompanyRoleCommandValidator : AbstractValidator<CreateCompanyRoleCommand>
{
    public CreateCompanyRoleCommandValidator()
    {
        _ = RuleFor(x => x.Name).NotEmpty();
        _ = RuleFor(x => x.Desc).NotEmpty();
    }
}
