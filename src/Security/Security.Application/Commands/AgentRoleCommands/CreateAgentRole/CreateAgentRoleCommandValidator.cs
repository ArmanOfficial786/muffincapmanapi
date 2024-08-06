namespace Security.Application.Commands.AgentRoleCommands.CreateAgentRole;
public class CreateAgentRoleCommandValidator : AbstractValidator<CreateAgentRoleCommand>
{
    public CreateAgentRoleCommandValidator()
    {
        _ = RuleFor(x => x.Name).NotEmpty();
        _ = RuleFor(x => x.Desc).NotEmpty();
    }
}
