using Common.Domain.Entities.InstitutionEntities;
using Shared.Application.ViewModel.QueryViewModels.InstitutionViewModels;

namespace Common.Application.Filter.InstitutionFilter;
public class FilterInstitutionCommandHandler : IRequestHandler<FilterInstitutionCommand, Response<List<InstitutionQueryViewModel>>>
{
    public readonly IUnitOfWork _unitOfWork;
    public readonly IMapper _mapper;
    public FilterInstitutionCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<List<InstitutionQueryViewModel>>> Handle(FilterInstitutionCommand req, CancellationToken cancellationToken)
    {
        try
        {
            var institutionRepo = _unitOfWork.Repository<Institution>();
            var filter = _mapper.Map<Shared.Domain.DTOs.Filter>(req);
            var filterInstituion = await institutionRepo
               .GetPaginatedListAsync(filter, null, cancellationToken);


            var PersonListVM = _mapper.Map<List<InstitutionQueryViewModel>>(filterInstituion.Rows);
            return Response<List<InstitutionQueryViewModel>>.SuccessResponse(PersonListVM);
        }
        catch
        (Exception ex)
        {
            return Response<List<InstitutionQueryViewModel>>.FailureResponse(Errors.Exception(ex));
        }

    }
}
