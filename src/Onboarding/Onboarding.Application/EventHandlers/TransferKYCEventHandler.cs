namespace Onboarding.Application.EventHandlers;
public class TransferKYCEventHandler : INotificationHandler<TransferKYCEvent>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    public TransferKYCEventHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }
    public async Task Handle(TransferKYCEvent notification, CancellationToken cancellationToken)
    {
        try
        {
            var userRegRepo = _unitOfWork.Repository<UserRegistration>();
            var cleanPersonRepo = _unitOfWork.Repository<Person>();
            var schemeCustomerRepo = _unitOfWork.Repository<SchemeCustomer>();
            var cleanInstitutionRepo = _unitOfWork.Repository<Institution>();
            var branchRepo = _unitOfWork.Repository<Branch>();
            var user = await userRegRepo.GetByIdAsync(notification.UserRegId, cancellationToken);
            if (user == null)
            {
                throw new RequestProcessingException();
            }
            var branchId = _currentUserService.BranchId!;
            var branch = branchRepo.GetById(branchId)!;
            if (user.Person == null && user.Institution == null)
            {
                throw new RequestProcessingException();
            }
            if (user.Person == null && user.Institution != null)
            {
                var cleanInstitution = InstitutionExtensions.ToCleanInstitution(user.Institution);
                var verifiedInstitution = InstitutionExtensions.InstChildToClean(user.Institution, cleanInstitution);
                cleanInstitutionRepo.Insert(verifiedInstitution);
                SchemeCustomer? schemeToAdd = new(branch, user.Scheme, null, verifiedInstitution, user, 0, false);
                schemeCustomerRepo.Insert(schemeToAdd);
            }
            else if (user.Institution == null && user.Person != null)
            {
                var cleanPerson = PersonExtensions.ToCleanPerson(user.Person);
                var verifiedPerson = PersonExtensions.ChildToClean(user.Person, cleanPerson);
                cleanPersonRepo.Insert(cleanPerson);
                SchemeCustomer? schemeToAdd = new(branch, user.Scheme, verifiedPerson, null, user, 0, false);
                schemeCustomerRepo.Insert(schemeToAdd);
            }
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            throw new RequestProcessingException(ex);
        }
    }

}
