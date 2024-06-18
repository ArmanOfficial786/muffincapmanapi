using System.Linq;
using OpenEnd.Domain.Entities.CustomerEntites;
using Shared.Application.Interfaces;
using Onboarding.Infrastructure.Repositories;

namespace Onboarding.Application.EventHandlers;
public class TransferKYCEventHandler : INotificationHandler<TransferKYCEvent>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public TransferKYCEventHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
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
#pragma warning disable CS8602
            //var user = userRegRepo.GetAll(x => x.Id == notification.UserRegId, null,
            //    x => x.Person, x => x.Institution,
            //    x => x.Person.Addresses, x => x.Person.Addresses).SingleOrDefault();
            var user = await userRegRepo.GetByIdAsync(notification.UserRegId, cancellationToken);
            if (user == null)
            {
                throw new RequestProcessingException();
            }
            var branchId = _currentUserService.UserId!;
            var branch = branchRepo.GetById(branchId)!;
            // var verifiedInsitution = _mapper.Map<Institution>(user.Institution);
            //var verifiedPerson = _mapper.Map<Person>(user.Person);
            if (user.Person == null)
            {
                //var verifiedInstitution = InstitutionExtensions.ToCleanInstitution(user.Institution);
                //cleanPersonRepo.Insert(verifiedInstitution);
                //SchemeCustomer? schemeToAdd = new(branch, user.Scheme, null, verifiedInstitution, user, 0, false);
            }
            else
            {
                var cleanPerson = PersonExtensions.ToCleanPerson(user.Person);
                cleanPersonRepo.Insert(cleanPerson);
                var verifiedPerson = PersonExtensions.ChildToClean(user.Person, cleanPerson);



                SchemeCustomer? schemeToAdd = new(branch, user.Scheme, verifiedPerson, null, user, 0, false);
            }
            //insert into scheme customer
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            throw new RequestProcessingException(ex);
        }
    }

}
