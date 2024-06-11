using Security.Domain.Enums;

namespace Workflow.Application.Commands.RequestProcessingCommands;
public class AddRequestProcessingCommand : IRequest<Response<string>>
{
    public Guid RequestId { get; private set; }
    public Guid ActionId { get; private set; }
    public Guid? ForwardUserId { get; private set; }
    public string Remarks { get; private set; }
    public ModuleEnum ModuleCode { get; private set; }

    public AddRequestProcessingCommand(Guid requestId, Guid actionId, Guid? forwardUserId, string remarks, ModuleEnum moduleCode)
    {
        RequestId = requestId;
        ActionId = actionId;
        ForwardUserId = forwardUserId;
        Remarks = remarks;
        ModuleCode = moduleCode;
    }
}
