namespace Security.Application.Commands.CompanyRoleCommands.CreateCompanyRole;
public class CreateCompanyRoleCommandValidator : AbstractValidator<CreateCompanyRoleCommand>
{
    public CreateCompanyRoleCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.Desc).NotEmpty();
    }
}
