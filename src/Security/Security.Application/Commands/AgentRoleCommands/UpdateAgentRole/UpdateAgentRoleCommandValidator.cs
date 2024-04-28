namespace Security.Application.Commands.AgentRoleCommands.UpdateAgentRole;
public class UpdateAgentRoleCommandValidator : AbstractValidator<UpdateAgentRoleCommand>
{
    public UpdateAgentRoleCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.Desc).NotEmpty();
        RuleFor(x => x.RoleModulePermissions).NotEmpty();
    }
}
