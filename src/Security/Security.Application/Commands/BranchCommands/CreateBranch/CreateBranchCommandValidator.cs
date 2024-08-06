namespace Security.Application.Commands.BranchCommands.CreateBranch;
public class CreateBranchCommandValidator : AbstractValidator<CreateBranchCommand>
{
    public CreateBranchCommandValidator()
    {
        _ = RuleFor(x => x.EngName).NotEmpty().MaximumLength(256);
        _ = RuleFor(x => x.NepName).NotEmpty().MaximumLength(256);
        _ = RuleFor(x => x.EngAddress).NotEmpty().MaximumLength(500);
        _ = RuleFor(x => x.NepAddress).NotEmpty().MaximumLength(500);
        _ = RuleFor(x => x.AgentRole).NotEmpty();
    }
}
