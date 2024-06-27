using Common.Domain.Entities.InstitutionEntities;
using Common.Domain.Entities.PersonEntities;
using Shared.Application.ViewModel.QueryViewModels;

namespace Common.Application.Queries.Customer;
public class GetCustomerByIdQueryHandler : IRequestHandler<GetCustomerByIdQuery, Response<UserRegistrationQueryViewModel>>
{
    private IUnitOfWork _unitOfWork;
    private IMapper _mapper;
    public GetCustomerByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    //public async Task<Response<UserRegistrationQueryViewModel>> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
    //{
    //    var personRepo = _unitOfWork.Repository<Person>();
    //    var institutionRepo = _unitOfWork.Repository<Institution>();

    //}

}
