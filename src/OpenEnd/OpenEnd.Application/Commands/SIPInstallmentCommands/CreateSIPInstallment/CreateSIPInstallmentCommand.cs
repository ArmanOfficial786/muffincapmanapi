
namespace OpenEnd.Application.Commands.SIPInstallmentCommands.CreateSIPInstallment;
public class CreateSIPInstallmentCommand : IRequest<Response<SIPInstallmentViewModel>>
{
    public Guid SIPId { get; set; }
    public string? ReturnURL { get; set; }
    public decimal Amount { get; set; }
}

