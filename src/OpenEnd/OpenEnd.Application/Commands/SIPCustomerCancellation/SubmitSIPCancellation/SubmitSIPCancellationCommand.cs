namespace OpenEnd.Application.Commands.SIPCustomerCancellation.SubmitSIPCancellation;
public record SubmitSIPCancellationCommand(Guid Id) : IRequest<Response<SIPCancellationViewModel>>;
