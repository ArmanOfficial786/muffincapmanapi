namespace Security.Application.Commands.AgentRoleCommands.UpdateAgentRole;
public class UpdateAgentRoleCommandValidator : AbstractValidator<UpdateAgentRoleCommand>
{
    public UpdateAgentRoleCommandValidator()
    {
        _ = RuleFor(x => x.Id).NotEmpty();
        _ = RuleFor(x => x.Name).NotEmpty();
        _ = RuleFor(x => x.Desc).NotEmpty();
        _ = RuleFor(x => x.ModulePermissions).NotEmpty();
    }
}
