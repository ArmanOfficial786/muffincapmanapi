using Security.Domain.Entities;
using Shared.Application.Common.Exceptions;

namespace OpenEnd.Application.EventHandlers;
public class ApproveSIPInstallmentEventHandler : INotificationHandler<ApproveSIInstallmentEvent>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    public ApproveSIPInstallmentEventHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }
    public async Task Handle(ApproveSIInstallmentEvent notification, CancellationToken cancellationToken)
    {
        try
        {
            var userId = _currentUserService.UserId ?? throw new UnauthorizedAccessException();
            var customerSIPRepo = _unitOfWork.Repository<SIPInstallment>();
            var userRepo = _unitOfWork.Repository<User>();
            SIPInstallment sip = await customerSIPRepo
                .GetSingleOrDefaultAsync(s => s.Id == notification.SIPInstallmentId, false, cancellationToken)
                ?? throw new RequestProcessingException();
            
            sip.Terminate();           
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (Exception)
        {
            throw;
        }
    }
}
