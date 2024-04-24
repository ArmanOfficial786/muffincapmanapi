namespace Common.Application.Commands.Common;
public record GetProvinceByIdQuery(int countryId):IRequest<List<ProvinceViewModel>>;
public class GetProvinceByIdHandler:IRequestHandler<GetProvinceByIdQuery, List<ProvinceViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetProvinceByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<List<ProvinceViewModel>> Handle(GetProvinceByIdQuery request, CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.Repository<Province>(); 
        var provinces = await repo.GetAll()
            .Where(x => x.CountryId == request.countryId)
            .ProjectTo<ProvinceViewModel>(_mapper.ConfigurationProvider)
            .ToListAsync();
        return provinces;
    }
}
