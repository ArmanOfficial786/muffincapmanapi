using Security.Domain.Entities;
using Shared.Application.Common.Exceptions;

namespace OpenEnd.Application.EventHandlers;
public class RejectSIPRegistrationEventHandler : INotificationHandler<RejectSIPRegistrationEvent>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    public RejectSIPRegistrationEventHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }
    public async Task Handle(RejectSIPRegistrationEvent notification, CancellationToken cancellationToken)
    {
        try
        {
            var userId = _currentUserService.UserId ?? throw new UnauthorizedAccessException();
            var customerSIPRepo = _unitOfWork.Repository<CustomerSIP>();
            var userRepo = _unitOfWork.Repository<User>();

            CustomerSIP sip = await customerSIPRepo
                .GetSingleOrDefaultAsync(s => s.Id == notification.CustomerSIPId, false, cancellationToken)
                ?? throw new RequestProcessingException();
            if (sip.IsVerified)
            {
                throw new RequestProcessingException("Already Verified.");
            }
            else if (sip.IsTerminated || sip.IsRejected)
            {
                throw new RequestProcessingException("Already Rejected");
            }
            sip.Reject();
            sip.SetUpdate(await userRepo.GetSingleOrDefaultAsync(u => u.Id == userId, false, cancellationToken));
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (Exception)
        {
            throw;
        }
    }
}
