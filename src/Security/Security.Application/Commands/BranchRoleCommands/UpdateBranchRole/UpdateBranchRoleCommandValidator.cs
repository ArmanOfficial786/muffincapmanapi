namespace Security.Application.Commands.BranchRoleCommands.UpdateBranchRole;
public class UpdateBranchRoleCommandValidator : AbstractValidator<UpdateBranchRoleCommand>
{
    public UpdateBranchRoleCommandValidator()
    {
        _ = RuleFor(x => x.Id).NotEmpty();
        _ = RuleFor(x => x.Name).NotEmpty();
        _ = RuleFor(x => x.Desc).NotEmpty();
    }
}
