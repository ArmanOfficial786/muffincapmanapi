using Shared.Application.ViewModel.CommandViewModels.InstitutionViewModels;

namespace Onboarding.Application.Queries.Institution.GetInstitution;
public class GetDirtyInstitutionQueryHandler:IRequestHandler<GetDirtyInstitutionQuery, Response<List<InstitutionViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetDirtyInstitutionQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;   
        _mapper = mapper;
    }
    public async Task<Response<List<InstitutionViewModel>>> Handle(GetDirtyInstitutionQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var repo = _unitOfWork.Repository<DirtyInstitution>();
            var resp = repo.GetAll().ProjectTo<InstitutionViewModel>(_mapper.ConfigurationProvider).ToList();
            await Task.Delay(0, cancellationToken);
            return Response<List<InstitutionViewModel>>.SuccessResponse(resp);
        }
        catch (Exception ex)
        {
            return Response<List<InstitutionViewModel>>.FailureResponse(Errors.Exception(ex));
        }


    }
}
