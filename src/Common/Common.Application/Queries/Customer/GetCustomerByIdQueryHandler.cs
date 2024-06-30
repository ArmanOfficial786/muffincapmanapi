using Common.Application.ViewModel;

namespace Common.Application.Queries.Customer;
public class GetCustomerByIdQueryHandler : IRequestHandler<GetCustomerByIdQuery, Response<CustomerViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public GetCustomerByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Response<CustomerViewModel>> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {

            var personRepo = _unitOfWork.Repository<Person>();
            var institutionRepo = _unitOfWork.Repository<Institution>();
            await Task.Delay(500);
            // var customerId = _currentUserService.CustomerId;
            var person = personRepo.GetAll(x => x.Id == request.id, null, x => x.Addresses,
                    x => x.ContactInfos, x => x.Documents, x => x.Relatives).SingleOrDefault();
            var institution = institutionRepo.GetAll(x => x.Id == request.id, null, x => x.InstitutionAddresses,
                    x => x.InstitutionContacts, x => x.InstitutionContactPersons).SingleOrDefault();
            if (person == null && institution == null)
            {
                return Response<CustomerViewModel>.FailureResponse(Errors.NotFound);
            }
            var result = new CustomerViewModel();
            var personVm = _mapper.Map<PersonQueryViewModel>(person);
            var institutionVm = _mapper.Map<InstitutionQueryViewModel>(institution);
            if (personVm == null && institutionVm != null)
            {
                result = _mapper.Map<CustomerViewModel>(institutionVm);
            }
            if (institutionVm == null && personVm != null)
            {
                result = _mapper.Map<CustomerViewModel>(personVm);
            }

            return Response<CustomerViewModel>.SuccessResponse(result);
        }
        catch (Exception ex)
        {
            return Response<CustomerViewModel>.FailureResponse(Errors.Exception(ex));
        }

    }

}
