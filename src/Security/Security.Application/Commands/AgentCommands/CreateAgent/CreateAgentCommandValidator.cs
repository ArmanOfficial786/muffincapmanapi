namespace Security.Application.Commands.AgentCommands.CreateAgent;
public class CreateAgentCommandValidator : AbstractValidator<CreateAgentCommand>
{
    public CreateAgentCommandValidator()
    {
        RuleFor(x => x.NepName).NotEmpty().MaximumLength(250);
        RuleFor(x => x.EngName).NotEmpty().MaximumLength(250);
        RuleFor(x => x.NepAddress).NotEmpty().MaximumLength(500);
        RuleFor(x => x.EngAddress).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Pan).NotEmpty().Length(9, 9);
        RuleFor(x => x.RegNo).NotEmpty().MaximumLength(20);
        RuleFor(x => x.IsParent).NotNull();
        // RuleFor(x => x.RoleId).NotEmpty();
    }
}
