namespace Security.Application.Commands.AgentCommands.UpdateAgent;
public class UpdateAgentCommandValidator : AbstractValidator<UpdateAgentCommand>
{
    public UpdateAgentCommandValidator()
    {
        _ = RuleFor(x => x.Id).NotEmpty();
        _ = RuleFor(x => x.NepName).NotEmpty().MaximumLength(250);
        _ = RuleFor(x => x.EngName).NotEmpty().MaximumLength(250);
        _ = RuleFor(x => x.NepAddress).NotEmpty().MaximumLength(500);
        _ = RuleFor(x => x.EngAddress).NotEmpty().MaximumLength(500);
        _ = RuleFor(x => x.Pan).NotEmpty().Length(9, 9);
        _ = RuleFor(x => x.RegNo).NotEmpty().MaximumLength(20);
        _ = RuleFor(x => x.RoleId).NotEmpty();
    }
}
