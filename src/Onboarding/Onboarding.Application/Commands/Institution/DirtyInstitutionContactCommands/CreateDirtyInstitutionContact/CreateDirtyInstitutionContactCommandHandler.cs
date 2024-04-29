using Shared.Domain.Entities.CommonEntities; 

namespace Onboarding.Application.Commands.Institution.DirtyInstitutionContactCommands.CreateDirtyInstitutionContact;
 
public class CreateDirtyInstitutionContactCommandHandler : IRequestHandler<CreateDirtyInstitutionContactCommand, Response<DirtyInstitutionContactViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public CreateDirtyInstitutionContactCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<DirtyInstitutionContactViewModel>> Handle(CreateDirtyInstitutionContactCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var repo = _unitOfWork.Repository<DirtyInstitutionContact>(); 
            var countryrepo= _unitOfWork.Repository<Country>();
            Country? country =countryrepo.GetById(request.CountryId)!;
            DirtyInstitutionContact entity = new(request.SeqNo,0, request.ContactValue, country); 
            await repo.InsertAsync(entity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            var resp = _mapper.Map<DirtyInstitutionContactViewModel>(entity);
            return Response<DirtyInstitutionContactViewModel>.SuccessResponse(resp, Messages.SavedSuccessfully);
            
        }
            catch (Exception ex)
        {
            return Response<DirtyInstitutionContactViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}

