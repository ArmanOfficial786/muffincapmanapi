namespace Common.Application.Queries.Common;
public record GetMunicipalityQuery : IRequest<List<MunicipalityViewModel>>;
public class GetMunicipalitiesHandler : IRequestHandler<GetMunicipalityQuery, List<MunicipalityViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetMunicipalitiesHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }


    public async Task<List<MunicipalityViewModel>> Handle(GetMunicipalityQuery request, CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.Repository<Municipality>();
        await Task.Delay(0, cancellationToken);
        return repo.GetAll().ProjectTo<MunicipalityViewModel>(_mapper.ConfigurationProvider).ToList();
    }
}
