using System.Text;

namespace Onboarding.Application.EventHandlers;
public class TransferKYCEventHandler : INotificationHandler<TransferKYCEvent>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly AppConfig _appConfig;
    private readonly IHashService _hashService;
    public TransferKYCEventHandler(
        IUnitOfWork unitOfWork, 
        ICurrentUserService currentUserService, 
        IOptions<AppConfig> appConfig, 
        IHashService hashService
    )
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _appConfig = appConfig.Value;
        _hashService = hashService;
    }
    public async Task Handle(TransferKYCEvent notification, CancellationToken cancellationToken)
    {
        try
        {
            var userRegRepo = _unitOfWork.Repository<UserRegistration>();
            var schemeCustomerRepo = _unitOfWork.Repository<SchemeCustomer>();
            var customerRepo = _unitOfWork.Repository<Customer>();
            var branchRepo = _unitOfWork.Repository<Branch>();
            var companyRepo = _unitOfWork.Repository<Company>();
            IRepository<CustomerUser> customerUserRepo = _unitOfWork.Repository<CustomerUser>();

            var user = await userRegRepo.GetByIdAsync(notification.UserRegId, cancellationToken);
            if (user == null)
            {
                throw new RequestProcessingException();
            }
            var branchId = _currentUserService.BranchId!;
            var branch = branchRepo.GetById(branchId)!;
            var companyId = _currentUserService.CompanyId ?? throw new UnauthorizedAccessException();
            var company = (await companyRepo.GetSingleOrDefaultAsync(x => x.Id == companyId, false, cancellationToken))!;

            if (user.Person == null && user.Institution == null)
            {
                throw new RequestProcessingException();
            }
            user.Approved();
            if (user.Person == null && user.Institution != null)
            {
                var cleanInstitution = user.Institution.ToCleanInstitution();
                Customer? customerToadd = new(null, cleanInstitution, user, company);
                //customerRepo.Insert(customerToadd);

                //user creation
                string name = cleanInstitution.Name;
                string userName = cleanInstitution.Boid;
                string? email = cleanInstitution.InstitutionContacts.First(x => x.SeqNo == 2).ContactValue;
                string? mobile = cleanInstitution.InstitutionContacts.First(x => x.SeqNo == 1).ContactValue;
                string token = GetPasswordResetToken();
                string hashedToken = _hashService.GetSHA256Hash(token);
                CustomerUser customerUser = new(
                    userName,
                    email,
                    null,
                    false,
                    null,
                    0,
                    hashedToken,
                    DateTime.UtcNow
                        .AddDays(_appConfig.FormattedPasswordSetTokenLifeTime.Day)
                        .AddHours(_appConfig.FormattedPasswordSetTokenLifeTime.Hour)
                        .AddMinutes(_appConfig.FormattedPasswordSetTokenLifeTime.Minute),
                    customerToadd);
                CustomerUserCreatedEvent createdEvent = new(userName, name, email, mobile, token);
                customerUser.AddDomainEvent(createdEvent);
                customerUserRepo.Insert(customerUser);
            }
            else if (user.Institution == null && user.Person != null)
            {
                var cleanPerson = user.Person.ToCleanPerson();
                Customer? customerToadd = new(cleanPerson, null, user, company);
                // customerRepo.Insert(customerToadd);

                //user creation
                string name = cleanPerson.FullName;
                string userName = cleanPerson.Boid!;
                string? email = cleanPerson.ContactInfos.First(x => x.SeqNo == 2).ContactValue;
                string? mobile = cleanPerson.ContactInfos.First(x => x.SeqNo == 1).ContactValue;
                string token = GetPasswordResetToken();
                string hashedToken = _hashService.GetSHA256Hash(token);
                CustomerUser customerUser = new(
                    userName,
                    email,
                    null,
                    false,
                    null,
                    0,
                    hashedToken,
                    DateTime.UtcNow
                        .AddDays(_appConfig.FormattedPasswordSetTokenLifeTime.Day)
                        .AddHours(_appConfig.FormattedPasswordSetTokenLifeTime.Hour)
                        .AddMinutes(_appConfig.FormattedPasswordSetTokenLifeTime.Minute),
                    customerToadd);
                CustomerUserCreatedEvent createdEvent = new(userName, name, email, mobile, token);
                customerUser.AddDomainEvent(createdEvent);
                customerUserRepo.Insert(customerUser);
            }
            _ = await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            if (ex.InnerException != null && ex.InnerException.Message.Contains("duplicate") && ex.InnerException.Message.Contains("boid"))
            {
                throw new RequestProcessingException("This BOID is already a customer");
            }
            throw new RequestProcessingException(ex);
        }
    }

    private static string GetPasswordResetToken()
    {
        char[] chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890".ToCharArray();
        int size = 64;
        byte[] data = new byte[4 * size];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(data);
        }
        StringBuilder result = new StringBuilder(size);
        for (int i = 0; i < size; i++)
        {
            var rnd = BitConverter.ToUInt32(data, i * 4);
            var idx = rnd % chars.Length;

            _ = result.Append(chars[idx]);
        }

        return result.ToString();
    }
}
