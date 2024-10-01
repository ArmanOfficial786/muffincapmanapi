namespace Common.Application.Queries.Common.GetDistrictByProvinceId;

public class GetMunicipalityByIdHandler
    : IRequestHandler<GetDistrictByProvinceIdQuery, Response<List<DistrictViewModel>>>
{
    private IUnitOfWork _unitOfWork;
    private IMapper _mapper;

    public GetMunicipalityByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<List<DistrictViewModel>>> Handle(
        GetDistrictByProvinceIdQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var repo = _unitOfWork.Repository<District>();
            var districts = await repo.GetListAsync<DistrictViewModel>(
                x => x.ProvinceId == request.provinceId,
                x => x.OrderBy(d => d.Name)
            );
            return Response<List<DistrictViewModel>>.SuccessResponse(districts);
        }
        catch (Exception ex)
        {
            return Response<List<DistrictViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
