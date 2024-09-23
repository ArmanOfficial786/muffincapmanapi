namespace OpenEnd.Application.Commands.CreateSIPCancellation.CreateSIPCancellationCommand;
public class CreateSIPCancellationCommand : IRequest<Response<SIPCancellationViewModel>>
{
    public Guid CustomerSIPId { get; set; }
}
