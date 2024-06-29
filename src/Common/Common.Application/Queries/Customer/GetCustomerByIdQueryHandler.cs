using Common.Domain.Entities.InstitutionEntities;
using Common.Domain.Entities.PersonEntities;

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
        var personRepo = _unitOfWork.Repository<Person>();
        var institutionRepo = _unitOfWork.Repository<Institution>();
        var person =await  personRepo.GetByIdAsync(request.id);
        var institution = institutionRepo.GetByIdAsync(request.id);
        if (person != null)
        {
            var personvm = _mapper.Map<CustomerViewModel>(person);
            return Response<CustomerViewModel>.SuccessResponse(personvm);
        }

        return Response<CustomerViewModel>.FailureResponse(Errors.NotFound);

    }

}
