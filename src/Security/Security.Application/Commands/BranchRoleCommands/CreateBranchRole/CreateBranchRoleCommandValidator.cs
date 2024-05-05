namespace Security.Application.Commands.BranchRoleCommands.CreateBranchRole;
public class CreateBranchRoleCommandValidator : AbstractValidator<CreateBranchRoleCommand>
{
    public CreateBranchRoleCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.Desc).NotEmpty();
    }
}
