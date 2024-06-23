using Common.Domain.Entities.PersonEntities;
using Shared.Domain.Enums;

namespace Common.Application.Filter.PersonFilter;
public class FilterKYCCommandHandler : IRequestHandler<FilterKYCCommand, Response<List<PersonQueryViewModel>>>
{
    public readonly IUnitOfWork _unitOfWork;
    public readonly IMapper _mapper;
    public FilterKYCCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;

    }
    public async Task<Response<List<PersonQueryViewModel>>> Handle(FilterKYCCommand req, CancellationToken cancellationToken)
    {
        try
        {

            var personRepo = _unitOfWork.Repository<Person>();
            var filter = _mapper.Map<Shared.Domain.DTOs.Filter>(req);
            var filterPerson = await personRepo
               .GetPaginatedListAsync(filter, null, cancellationToken);


            var PersonListVM = _mapper.Map<List<PersonQueryViewModel>>(filterPerson.Rows);
            return Response<List<PersonQueryViewModel>>.SuccessResponse(PersonListVM);
        }
        catch
        (Exception ex)
        {
            return Response<List<PersonQueryViewModel>>.FailureResponse(Errors.Exception(ex));
        }

    }

}
