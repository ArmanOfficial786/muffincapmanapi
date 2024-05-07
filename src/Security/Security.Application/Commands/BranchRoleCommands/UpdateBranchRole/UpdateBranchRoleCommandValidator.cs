namespace Security.Application.Commands.BranchRoleCommands.UpdateBranchRole;
public class UpdateBranchRoleCommandValidator : AbstractValidator<UpdateBranchRoleCommand>
{
    public UpdateBranchRoleCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.Desc).NotEmpty();
    }
}
