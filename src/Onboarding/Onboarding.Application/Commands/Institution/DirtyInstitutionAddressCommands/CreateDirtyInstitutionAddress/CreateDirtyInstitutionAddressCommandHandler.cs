using Security.Domain.Entities;
using Shared.Domain.Entities.CommonEntities;

namespace Onboarding.Application.Commands.Institution.DirtyInstitutionAddressCommands.CreateDirtyInstitution; 
public class CreateDirtyInstitutionAddressCommandHandler : IRequestHandler<CreateDirtyInstitutionAddressCommand, Response<DirtyInstitutionAddressViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public CreateDirtyInstitutionAddressCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<DirtyInstitutionAddressViewModel>> Handle(CreateDirtyInstitutionAddressCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var repo = _unitOfWork.Repository<DirtyInstitutionAddress>();
            var countryrepo = _unitOfWork.Repository<Country>();
            var provincerepo = _unitOfWork.Repository<Province>();
            Country? country_ = countryrepo.GetById(request.CountryId)!;
            Province? province_ = provincerepo.GetById(request.ProvinceId)!;
            Municipality m = new Municipality(1, "CD2", 1, province_);
            //var Municipalityrepo = _unitOfWork.Repository<Municipality>();
            // Municipality? municipality_ = Municipalityrepo.GetById(request.MunicipalityId)!; 

            var institutionrepo = _unitOfWork.Repository<DirtyInstitution>();
            //DirtyInstitution? inst = institutionrepo.GetAll();
            DirtyInstitutionAddress entity = new(request.AddressType
                        , country_, province_, request.StateName, request.City,
                        m, request.WardNo, request.AddressLine1, request.AddressLine2);
             
            //DirtyInstitution.AddAddress(entity);
            await repo.InsertAsync(entity);


            await _unitOfWork.SaveChangesAsync(cancellationToken);
            var resp = _mapper.Map<DirtyInstitutionAddressViewModel>(entity);
            return Response<DirtyInstitutionAddressViewModel>.SuccessResponse(resp, Messages.SavedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<DirtyInstitutionAddressViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}

