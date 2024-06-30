using Common.Domain.Entities.InstitutionEntities;
using Common.Domain.Entities.PersonEntities;
using Shared.Application.ViewModel.QueryViewModels.PersonViewModels;

namespace Common.Application.Queries.Customer;
public class GetCustomerByIdQueryHandler : IRequestHandler<GetCustomerByIdQuery, Response<CustomerViewModel>>
{
    private IUnitOfWork _unitOfWork;
    private IMapper _mapper;
    public GetCustomerByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<CustomerViewModel>> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {

            var personRepo = _unitOfWork.Repository<Person>();
            var institutionRepo = _unitOfWork.Repository<Institution>();
            var person = await personRepo.GetByIdAsync(request.id);
            var institution = institutionRepo.GetByIdAsync(request.id);
            var prsonvm=  _mapper.Map<PersonQueryViewModel>(person);
            var result = _mapper.Map<CustomerViewModel>(prsonvm);
            if (person != null)
            {
                //var personvm = _mapper.Map<CustomerViewModel>(person);
                //return Response<CustomerViewModel>.SuccessResponse(personvm);
            }

            return Response<CustomerViewModel>.FailureResponse(Errors.NotFound);
        }
        catch (Exception ex)
        {
            return Response<CustomerViewModel>.FailureResponse(Errors.Exception(ex));
        }

    }

}
