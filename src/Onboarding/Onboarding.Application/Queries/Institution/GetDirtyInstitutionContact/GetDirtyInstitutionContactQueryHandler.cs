namespace Onboarding.Application.Queries.Institution.GetInstitutionContact;
public class GetDirtyInstitutionContactQueryHandler:IRequestHandler<GetDirtyInstitutionContactQuery, Response<List<InstitutionContactViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetDirtyInstitutionContactQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Response<List<InstitutionContactViewModel>>> Handle(GetDirtyInstitutionContactQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var repo = _unitOfWork.Repository<DirtyInstitutionContact>();
            var resp = repo.GetAll().ProjectTo<InstitutionContactViewModel>(_mapper.ConfigurationProvider).ToList();
            await Task.Delay(0, cancellationToken);
            return Response<List<InstitutionContactViewModel>>.SuccessResponse(resp);
        }
        catch (Exception ex)
        {
            return Response<List<InstitutionContactViewModel>>.FailureResponse(Errors.Exception(ex));
        }


    }
}
