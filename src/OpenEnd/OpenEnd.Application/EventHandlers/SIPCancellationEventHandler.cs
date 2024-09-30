using OpenEnd.Domain.Entities.CancellationEntities;
using Shared.Application.Common.Exceptions;

namespace OpenEnd.Application.EventHandlers;

public class SIPCancellationEventHandler : INotificationHandler<SIPCancellationEvent>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly AppConfig _appConfig;

    public SIPCancellationEventHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IOptions<AppConfig> appConfig
    )
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _appConfig = appConfig.Value;
    }

    public async Task Handle(SIPCancellationEvent notification, CancellationToken cancellationToken)
    {
        try
        {
            var sipRepo = _unitOfWork.Repository<CustomerSIP>();
            var cancellationRepo = _unitOfWork.Repository<SIPCancellation>();
            var cancellation =
                cancellationRepo
                    .GetAll(c => c.Id == notification.CustomerSIPId, null, c => c.CustomerSIP)
                    .SingleOrDefault() ?? throw new Exception("Invalid");
            if (cancellation.CustomerSIP.IsTerminated)
                throw new Exception("SIP Already Cancelled");
            cancellation.Approve();
            cancellation.CustomerSIP.Terminate();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            if (
                ex.InnerException != null
                && ex.InnerException.Message.Contains("duplicate")
                && ex.InnerException.Message.Contains("boid")
            )
            {
                throw new RequestProcessingException("This SIP is already Cancelled.");
            }
            throw new RequestProcessingException(ex.Message);
        }
    }
}
