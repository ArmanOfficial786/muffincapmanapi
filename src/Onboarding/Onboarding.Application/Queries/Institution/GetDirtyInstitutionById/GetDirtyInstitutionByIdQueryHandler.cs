using Shared.Application.ViewModel.CommandViewModels.InstitutionViewModels;

namespace Onboarding.Application.Queries.Institution.GetDirtyInstitutionById;
public class GetDirtyInstitutionByIdQueryHandler :IRequestHandler<GetDirtyInstitutionByIdQuery, Response<InstitutionViewModel>>
{ 
    private IUnitOfWork _unitOfWork;
    private IMapper _mapper;
    public GetDirtyInstitutionByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Response<InstitutionViewModel>> Handle(GetDirtyInstitutionByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {

        var repo = _unitOfWork.Repository<DirtyInstitution>();
        DirtyInstitution? resp = await repo.GetByIdAsync(request.id); 
        if (resp != null)
        return Response<InstitutionViewModel>.SuccessResponse(_mapper.Map<InstitutionViewModel>(resp)); 
        else
            return Response<InstitutionViewModel>.FailureResponse(Errors.NotFound);
        }
        catch (Exception ex)
        {
            return Response<InstitutionViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
