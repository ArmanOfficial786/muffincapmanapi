namespace Security.Application.Commands.BranchRoleCommands.CreateBranchRole;
public class CreateBranchRoleCommandValidator : AbstractValidator<CreateBranchRoleCommand>
{
    public CreateBranchRoleCommandValidator()
    {
        _ = RuleFor(x => x.Name).NotEmpty();
        _ = RuleFor(x => x.Desc).NotEmpty();
    }
}
