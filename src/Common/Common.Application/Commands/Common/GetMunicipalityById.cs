using Common.Application.Queries.Common;

namespace Common.Application.Commands.Common;
public record GetMunicipalityByIdQuery(int provinceId) : IRequest<List<MunicipalityViewModel>>;


public class GetMunicipalityByIdHandler:IRequestHandler<GetMunicipalityByIdQuery, List<MunicipalityViewModel>>
{
    private IUnitOfWork _unitOfWork;
    private IMapper _mapper; 
    public GetMunicipalityByIdHandler(IUnitOfWork unitOfWork, IMapper mapper )
    { 
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<List<MunicipalityViewModel>> Handle(GetMunicipalityByIdQuery request, CancellationToken cancellationToken)
    {
        {
            var repo = _unitOfWork.Repository<Municipality>(); 
            var municipalitites = await repo.GetAll()
                .Where(x=>x.ProvinceId== request.provinceId)
                .ProjectTo<MunicipalityViewModel>(_mapper.ConfigurationProvider)
                .ToListAsync();
             return municipalitites;

        }
    }
}
