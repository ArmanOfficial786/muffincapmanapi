namespace Onboarding.Application.EventHandlers;
public class TransferKYCEventHandler : INotificationHandler<TransferKYCEvent>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public TransferKYCEventHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task Handle(TransferKYCEvent notification, CancellationToken cancellationToken)
    {
        var userRegRepo = _unitOfWork.Repository<UserRegistration>();
        var cleanPersonRepo = _unitOfWork.Repository<Person>();
        var cleanInstitutionRepo = _unitOfWork.Repository<Institution>();
        var user = userRegRepo.GetAll(x => x.Id == notification.userRegId, null, x => x.Person, x => x.Institution).SingleOrDefault();
        if (user == null)
        {
            throw new RequestProcessingException();
        }
        var verifiedInsitution = _mapper.Map<Institution>(user.Institution);
        var verifiedPerson = _mapper.Map<Person>(user.Person);
        if (user.Person == null)
        {
            cleanInstitutionRepo.Insert(verifiedInsitution);
        }
        else
        {
            cleanPersonRepo.Insert(verifiedPerson);
        }
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

}
