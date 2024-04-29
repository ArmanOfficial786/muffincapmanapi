namespace Onboarding.Application.Queries.Institution.GetInstitution;
public class GetDirtyInstitutionQueryHandler:IRequestHandler<GetDirtyInstitutionQuery, Response<List<DirtyInstitutionViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetDirtyInstitutionQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;   
        _mapper = mapper;
    }
    public async Task<Response<List<DirtyInstitutionViewModel>>> Handle(GetDirtyInstitutionQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var repo = _unitOfWork.Repository<DirtyInstitution>();
            var resp = repo.GetAll().ProjectTo<DirtyInstitutionViewModel>(_mapper.ConfigurationProvider).ToList();
            await Task.Delay(0, cancellationToken);
            return Response<List<DirtyInstitutionViewModel>>.SuccessResponse(resp);
        }
        catch (Exception ex)
        {
            return Response<List<DirtyInstitutionViewModel>>.FailureResponse(Errors.Exception(ex));
        }


    }
}
