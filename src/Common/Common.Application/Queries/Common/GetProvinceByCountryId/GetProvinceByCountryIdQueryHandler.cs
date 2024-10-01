namespace Common.Application.Queries.Common.GetProvinceById;

public class GetProvinceByIdQueryHandler
    : IRequestHandler<GetProvinceByCountryIdQuery, Response<List<ProvinceViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetProvinceByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Response<List<ProvinceViewModel>>> Handle(
        GetProvinceByCountryIdQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var repo = _unitOfWork.Repository<Province>();
            var provinces = await repo.GetListAsync<ProvinceViewModel>(x =>
                x.CountryId == request.countryId
            );
            return Response<List<ProvinceViewModel>>.SuccessResponse(
                provinces.OrderBy(x => x.Name).ToList()
            );
        }
        catch (Exception ex)
        {
            return Response<List<ProvinceViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
