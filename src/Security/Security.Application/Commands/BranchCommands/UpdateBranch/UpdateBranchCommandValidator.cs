namespace Security.Application.Commands.BranchCommands.UpdateBranch;
public class UpdateBranchCommandValidator : AbstractValidator<UpdateBranchCommand>
{
    public UpdateBranchCommandValidator()
    {
        _ = RuleFor(x => x.Id).NotNull();
        _ = RuleFor(x => x.EngName).NotEmpty().MaximumLength(256);
        _ = RuleFor(x => x.NepName).NotEmpty().MaximumLength(256);
        _ = RuleFor(x => x.EngAddress).NotEmpty().MaximumLength(500);
        _ = RuleFor(x => x.NepAddress).NotEmpty().MaximumLength(500);
        _ = RuleFor(x => x.AgentRole).NotEmpty();
    }
}
