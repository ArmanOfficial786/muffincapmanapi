using Common.Application.Queries.Common.ViewModels;

namespace Common.Application.Queries.Common.GetProvinceById;
public class GetProvinceByIdHandler : IRequestHandler<GetProvinceByIdQuery, Response<List<ProvinceViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetProvinceByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<List<ProvinceViewModel>>> Handle(GetProvinceByIdQuery request, CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.Repository<Province>();
        var provinces = await repo.GetAll(x => x.CountryId == request.countryId)
            .ProjectTo<ProvinceViewModel>(_mapper.ConfigurationProvider)
            .ToListAsync();
        if (provinces.Count == 0)
            return Response<List<ProvinceViewModel>>.FailureResponse(Errors.NotFound);
        else
            return Response<List<ProvinceViewModel>>.SuccessResponse(provinces);
    }
}
