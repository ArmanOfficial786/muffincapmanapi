namespace Security.Application.Commands.AgentCommands.CreateAgent;
public class CreateAgentCommandValidator : AbstractValidator<CreateAgentCommand>
{
    public CreateAgentCommandValidator()
    {
        _ = RuleFor(x => x.NepName).NotEmpty().MaximumLength(250);
        _ = RuleFor(x => x.EngName).NotEmpty().MaximumLength(250);
        _ = RuleFor(x => x.NepAddress).NotEmpty().MaximumLength(500);
        _ = RuleFor(x => x.EngAddress).NotEmpty().MaximumLength(500);
        _ = RuleFor(x => x.Pan).NotEmpty().Length(9, 9);
        _ = RuleFor(x => x.RegNo).NotEmpty().MaximumLength(20);
        _ = RuleFor(x => x.RoleId).NotEmpty();
    }
}
