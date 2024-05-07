namespace Security.Application.Commands.BranchCommands.UpdateBranch;
public class UpdateBranchCommandValidator : AbstractValidator<UpdateBranchCommand>
{
    public UpdateBranchCommandValidator()
    {
        RuleFor(x => x.Id).NotNull();
        RuleFor(x => x.EngName).NotEmpty().MaximumLength(256);
        RuleFor(x => x.NepName).NotEmpty().MaximumLength(256);
        RuleFor(x => x.EngAddress).NotEmpty().MaximumLength(500);
        RuleFor(x => x.NepAddress).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Agent).NotNull();
        RuleFor(x => x.AgentRole).NotEmpty();
    }
}
