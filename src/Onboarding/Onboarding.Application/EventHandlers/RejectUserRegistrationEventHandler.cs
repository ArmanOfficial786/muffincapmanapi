namespace Onboarding.Application.EventHandlers;
public class RejectUserRegistrationEventHandler : INotificationHandler<RejectUserRegistrationEvent>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    public RejectUserRegistrationEventHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }
    public async Task Handle(RejectUserRegistrationEvent notification, CancellationToken cancellationToken)
    {
        try
        {
            var userId = _currentUserService.UserId ?? throw new UnauthorizedAccessException();
            var userRegistrationRepo = _unitOfWork.Repository<UserRegistration>();
            var userRepo = _unitOfWork.Repository<User>();

            UserRegistration reg = await userRegistrationRepo
                .GetSingleOrDefaultAsync(ur => ur.Id == notification.UserRegId, false, cancellationToken)
                ?? throw new RequestProcessingException();

            if (reg.VerificationStatus != VerificationStatus.Submitted)
            {
                throw new RequestProcessingException("Already Processed");
            }
            User? user = await userRepo.GetSingleOrDefaultAsync(u => u.Id == userId, false, cancellationToken);
            reg.Reject();
            reg.SetUpdate(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (Exception)
        {
            throw;
        }
    }
}
