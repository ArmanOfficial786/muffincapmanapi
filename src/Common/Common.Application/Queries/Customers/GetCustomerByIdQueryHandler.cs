using Common.Application.ViewModel;
using MutualFund.Application.ViewModels.SchemeViewModels;
using OpenEnd.Domain.Entities.CustomerEntites;
using Shared.Application.ViewModel.CommandViewModels.InstitutionViewModels;

namespace Common.Application.Queries.Customers;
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
            var customerRepo = _unitOfWork.Repository<Customer>();
            await Task.Delay(500);
            var customerId = _currentUserService.CustomerId ?? throw new UnauthorizedAccessException(); 
           // var customerId = new Guid("A1F25188-8BE9-4770-B99B-9FE088118E22");
            var customer = customerRepo
                .GetAll(x => x.Id == customerId, null, x => x.Person, x => x.Institution, x => x.Schemes).SingleOrDefault();
            if (customer == null)
            {
                return Response<CustomerViewModel>.FailureResponse(Errors.NotFound);
            }
            InstitutionQueryViewModel? institutionVm = null;
            PersonQueryViewModel? personVm = null;
            SchemeViewModel? schemeVm = null;
            if (customer.Person == null && customer.Institution == null)
            {
                return Response<CustomerViewModel>.FailureResponse(Errors.NotFound);
            }
            if (customer.Institution != null)
            {
                var institution = institutionRepo.GetAll(x => x.Id == customer.Institution.Id, null, x => x.InstitutionAddresses,
                  x => x.InstitutionContacts, x => x.InstitutionContactPersons).SingleOrDefault();
                institutionVm = _mapper.Map<InstitutionQueryViewModel>(institution);
            }
            if (customer.Person != null)
            {
                var person = personRepo.GetAll(x => x.Id == customer.Person.Id, null, x => x.Addresses,
                    x => x.ContactInfos, x => x.Documents, x => x.Relatives).SingleOrDefault();
                personVm = _mapper.Map<PersonQueryViewModel>(person);
            }
            if (customer.Schemes.Count > 0)
            {
                foreach (var scheme in customer.Schemes)
                {
                    schemeVm = _mapper.Map<SchemeViewModel>(scheme);

                }
            }
            var result = _mapper.Map<CustomerViewModel>((institutionVm, personVm, schemeVm));

            return Response<CustomerViewModel>.SuccessResponse(result);
        }
        catch (Exception ex)
        {
            return Response<CustomerViewModel>.FailureResponse(Errors.Exception(ex));
        }

    }

}
