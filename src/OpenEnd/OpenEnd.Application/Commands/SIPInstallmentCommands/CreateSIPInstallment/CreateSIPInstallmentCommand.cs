namespace OpenEnd.Application.Commands.SIPInstallmentCommands.CreateSIPInstallment;
public class CreateSIPInstallmentCommand : IRequest<Response<SIPInstallmentViewModel>>
{
    public List<Guid> SIPInstallmentIds { get; set; } = new List<Guid>();
    public string? ReturnURL { get; set; }
    
}
 

