using Common.Application.Queries.Common.ViewModels;

namespace Common.Application.Queries.Common;
public record GetCountriesQuery:IRequest<List<CountryViewModel>>;
public class GetCountriesHandler :IRequestHandler<GetCountriesQuery, List<CountryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetCountriesHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<List<CountryViewModel>> Handle(GetCountriesQuery request, CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.Repository<Country>();
        return await repo.GetAll().ProjectTo<CountryViewModel>(_mapper.ConfigurationProvider).ToListAsync();

    }
}
