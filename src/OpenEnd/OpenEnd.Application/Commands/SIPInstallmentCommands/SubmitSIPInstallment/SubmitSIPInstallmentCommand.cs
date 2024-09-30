namespace OpenEnd.Application.Commands.SIPInstallmentCommands.SubmitSIPInstallment;
public record SubmitSIPInstallmentCommand(Guid Id) : IRequest<Response<SIPInstallmentViewModel>>;
