namespace Common.Application.Queries.Common.GetMunicipalityByDistrictId;

public class GetMunicipalityByDistrictIdQueryHandler
    : IRequestHandler<GetMunicipalityByDistrictIdQuery, Response<List<MunicipalityViewModel>>>
{
    private IUnitOfWork _unitOfWork;
    private IMapper _mapper;

    public GetMunicipalityByDistrictIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<List<MunicipalityViewModel>>> Handle(
        GetMunicipalityByDistrictIdQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var repo = _unitOfWork.Repository<Municipality>();
            var municipalitites = await repo.GetListAsync<MunicipalityViewModel>(
                x => x.DistrictId == request.districtId,
                x => x.OrderBy(m => m.Name)
            );
            return Response<List<MunicipalityViewModel>>.SuccessResponse(municipalitites);
        }
        catch (Exception ex)
        {
            return Response<List<MunicipalityViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
