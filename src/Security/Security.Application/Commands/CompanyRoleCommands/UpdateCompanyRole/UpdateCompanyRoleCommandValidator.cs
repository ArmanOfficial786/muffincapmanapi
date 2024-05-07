namespace Security.Application.Commands.CompanyRoleCommands.UpdateCompanyRole;
public class UpdateCompanyRoleCommandValidator : AbstractValidator<UpdateCompanyRoleCommand>
{
    public UpdateCompanyRoleCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.Desc).NotEmpty();
    }
}
