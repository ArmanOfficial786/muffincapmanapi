namespace Onboarding.Application.EventHandlers;

public class RejectUserRegistrationEventHandler : INotificationHandler<RejectUserRegistrationEvent>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IEmailService _emailSender;

    public RejectUserRegistrationEventHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IEmailService emailSender
    )
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _emailSender = emailSender;
    }

    public async Task Handle(
        RejectUserRegistrationEvent notification,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var userId = _currentUserService.UserId ?? throw new UnauthorizedAccessException();
            var userRegistrationRepo = _unitOfWork.Repository<UserRegistration>();
            var userRepo = _unitOfWork.Repository<User>();

            var reg =
                await userRegistrationRepo.GetByIdAsync(notification.UserRegId, cancellationToken)
                ?? throw new RequestProcessingException();
            ;

            if (reg.VerificationStatus != VerificationStatus.Submitted)
            {
                throw new RequestProcessingException("Already Processed");
            }
            User? user = await userRepo.GetSingleOrDefaultAsync(
                u => u.Id == userId,
                false,
                cancellationToken
            );
            reg.Reject();
            reg.SetUpdate(user);

            string? username = null,
                fullname = null,
                email = null;

            if (reg.Person != null)
            {
                username = reg.Person.Boid;
                fullname = reg.Person.FullName;
                email = reg
                    .Person.Contacts.First(x => x.ContactType == ContactType.Email)
                    .ContactValue;
            }
            else if (reg.Institution != null)
            {
                username = reg.Institution.Boid;
                fullname = reg.Institution.Name;
                email = reg
                    .Institution.InstitutionContacts.First(x => x.ContactType == ContactType.Email)
                    .ContactValue;
            }

            if (email == null)
            {
                throw new RequestProcessingException();
            }

            RegistrationRejectedMailModel model =
                new(username ?? "", fullname ?? "", notification.Remarks);
            string subject = "Registration Rejected";
            await _emailSender.SendEmail<RegistrationRejectedMailModel>(
                email,
                subject,
                TemplatesList.RegistrationRejectedEmail,
                model
            );

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (Exception)
        {
            throw;
        }
    }
}
