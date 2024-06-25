using System.Text;
using BCrypter = BCrypt.Net.BCrypt;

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
            var schemeCustomerRepo = _unitOfWork.Repository<SchemeCustomer>();
            var branchRepo = _unitOfWork.Repository<Branch>();
            IRepository<CustomerUser> customerUserRepo = _unitOfWork.Repository<CustomerUser>();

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
                var cleanInstitution = user.Institution.ToCleanInstitution();
                SchemeCustomer? schemeToAdd = new(branch, user.Scheme, null, cleanInstitution, user, 0, false);
                schemeCustomerRepo.Insert(schemeToAdd);

                //user creation
                string name = cleanInstitution.Name;
                string userName = GetUsername(name);
                string password = GetDefaultPassword();
                string? email = cleanInstitution.InstitutionContacts.First(x => x.SeqNo == 2).ContactValue;
                string? mobile = cleanInstitution.InstitutionContacts.First(x => x.SeqNo == 1).ContactValue;

                CustomerUser customerUser = new(
                    userName,
                    email,
                    GetHashedPassword(password),
                    false,
                    null,
                    0,
                    schemeToAdd);
                CustomerUserCreatedEvent createdEvent = new(userName, password, name, email, mobile);
                customerUser.AddDomainEvent(createdEvent);
                customerUserRepo.Insert(customerUser);
            }
            else if (user.Institution == null && user.Person != null)
            {
                var cleanPerson = user.Person.ToCleanPerson();
                SchemeCustomer? schemeToAdd = new(branch, user.Scheme, cleanPerson, null, user, 0, false);
                schemeCustomerRepo.Insert(schemeToAdd);

                //user creation
                string name = $"{cleanPerson.FirstName} {cleanPerson.LastName}";
                string userName = GetUsername(name);
                string password = GetDefaultPassword();
                string? email = cleanPerson.ContactInfos.First(x => x.SeqNo == 2).ContactValue;
                string? mobile = cleanPerson.ContactInfos.First(x => x.SeqNo == 1).ContactValue;

                CustomerUser customerUser = new(
                    userName,
                    email,
                    GetHashedPassword(password),
                    false,
                    null,
                    0,
                    schemeToAdd);
                CustomerUserCreatedEvent createdEvent = new(userName, password, name, email, mobile);
                customerUser.AddDomainEvent(createdEvent);
                customerUserRepo.Insert(customerUser);
            }
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            throw new RequestProcessingException(ex);
        }
    }

    private string GetDefaultPassword()
    {
        char[] chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890".ToCharArray();
        int size = 8;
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

            result.Append(chars[idx]);
        }

        return result.ToString();
    }

    private string GetHashedPassword(string password)
    {
        return BCrypter.HashPassword(password);
    }

    private string GetUsername(string name)
    {
        string userName = string.Join(string.Empty, name.Replace(" ", string.Empty));
        Random random = new();
        userName += random.Next(1000, 9999);
        return userName;
    }
}
