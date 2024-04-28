namespace Common.Application.Queries.Common;
public record GetCountriesQuery : IRequest<Response<List<CountryViewModel>>>;
public class GetCountriesHandler : IRequestHandler<GetCountriesQuery, Response<List<CountryViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetCountriesHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<List<CountryViewModel>>> Handle(GetCountriesQuery request, CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.Repository<Country>();
        var resp = await repo.GetAll().ProjectTo<CountryViewModel>(_mapper.ConfigurationProvider).ToListAsync();
        if (resp.Count == 0)
            return Response<List<CountryViewModel>>.FailureResponse(Errors.NotFound);
        else
            return Response<List<CountryViewModel>>.SuccessResponse(resp);

    }
}
