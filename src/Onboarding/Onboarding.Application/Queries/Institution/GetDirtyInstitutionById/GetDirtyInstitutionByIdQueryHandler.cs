using Onboarding.Application.ViewModels.Institution;
using Shared.Domain.DTOs;

namespace Onboarding.Application.Queries.Institution.GetDirtyInstitutionById;
public class GetDirtyInstitutionByIdQueryHandler :IRequestHandler<GetDirtyInstitutionByIdQuery, Response<DirtyInstitutionViewModel>>
{ 
    private IUnitOfWork _unitOfWork;
    private IMapper _mapper;
    public GetDirtyInstitutionByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Response<DirtyInstitutionViewModel>> Handle(GetDirtyInstitutionByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {

        var repo = _unitOfWork.Repository<DirtyInstitution>();
        DirtyInstitution? resp = await repo.GetByIdAsync(request.id); 
        if (resp != null)
        return Response<DirtyInstitutionViewModel>.SuccessResponse(_mapper.Map<DirtyInstitutionViewModel>(resp)); 
        else
            return Response<DirtyInstitutionViewModel>.FailureResponse(Errors.NotFound);
        }
        catch (Exception ex)
        {
            return Response<DirtyInstitutionViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
