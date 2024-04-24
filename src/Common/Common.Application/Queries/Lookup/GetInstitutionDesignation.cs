namespace Common.Application.Queries.Lookup;
public record GetInstitutionDesignationQuery:IRequest<List<InstitutionDesignationViewModel>>;
public class GetInstitutionDesignationHandler:IRequestHandler<GetInstitutionDesignationQuery, List<InstitutionDesignationViewModel>>
{
    private IUnitOfWork _unitOfWork;
    private IMapper _mapper;
    public GetInstitutionDesignationHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<List<InstitutionDesignationViewModel>> Handle(GetInstitutionDesignationQuery request, CancellationToken cancellation)
    {
        var repo = _unitOfWork.Repository<InstitutionDesignation>();
        return await repo.GetAll().ProjectTo<InstitutionDesignationViewModel>(_mapper.ConfigurationProvider).ToListAsync();
    }
}
