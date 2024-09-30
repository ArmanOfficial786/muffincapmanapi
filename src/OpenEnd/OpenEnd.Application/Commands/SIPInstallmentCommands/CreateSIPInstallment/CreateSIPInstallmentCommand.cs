namespace OpenEnd.Application.Commands.SIPInstallmentCommands.CreateSIPInstallment;
public class CreateSIPInstallmentCommand : IRequest<Response<SIPInstallmentViewModel>>
{
    public Guid SIPInstallmentId { get; set; }    
    public decimal Amount { get; set; }
    public string? ReturnURL { get; set; }
    
}

