namespace Security.Application.Commands.BranchCommands.CreateBranch;
public class CreateBranchCommandValidator : AbstractValidator<CreateBranchCommand>
{
    public CreateBranchCommandValidator()
    {
        RuleFor(x => x.EngName).NotEmpty().MaximumLength(256);
        RuleFor(x => x.NepName).NotEmpty().MaximumLength(256);
        RuleFor(x => x.EngAddress).NotEmpty().MaximumLength(500);
        RuleFor(x => x.NepAddress).NotEmpty().MaximumLength(500);
        RuleFor(x => x.AgentId).NotEmpty();
        RuleFor(x => x.RoleId).NotEmpty();
    }
}
