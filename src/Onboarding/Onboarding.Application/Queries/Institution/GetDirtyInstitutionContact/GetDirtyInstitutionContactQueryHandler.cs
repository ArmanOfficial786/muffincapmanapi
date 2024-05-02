using Shared.Application.ViewModel.CommandViewModels;

namespace Onboarding.Application.Queries.Institution.GetInstitutionContact;
public class GetDirtyInstitutionContactQueryHandler:IRequestHandler<GetDirtyInstitutionContactQuery, Response<List<ContactViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetDirtyInstitutionContactQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Response<List<ContactViewModel>>> Handle(GetDirtyInstitutionContactQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var repo = _unitOfWork.Repository<DirtyInstitutionContact>();
            var resp = repo.GetAll().ProjectTo<ContactViewModel>(_mapper.ConfigurationProvider).ToList();
            await Task.Delay(0, cancellationToken);
            return Response<List<ContactViewModel>>.SuccessResponse(resp);
        }
        catch (Exception ex)
        {
            return Response<List<ContactViewModel>>.FailureResponse(Errors.Exception(ex));
        }


    }
}
