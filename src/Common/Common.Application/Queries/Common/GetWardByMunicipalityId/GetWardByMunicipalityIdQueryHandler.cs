namespace Common.Application.Queries.Common.GetWardByMunicipalityId;

public class GetWardByMunicipalityIdQueryHandler
    : IRequestHandler<GetWardByMunicipalityIdQuery, Response<List<WardViewModel>>>
{
    private IUnitOfWork _unitOfWork;
    private IMapper _mapper;

    public GetWardByMunicipalityIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<List<WardViewModel>>> Handle(
        GetWardByMunicipalityIdQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var repo = _unitOfWork.Repository<Ward>();
            var wards = await repo.GetListAsync<WardViewModel>(
                x => x.MunicipalityId == request.municipalityId,
                x => x.OrderBy(m => m.WardNo)
            );
            return Response<List<WardViewModel>>.SuccessResponse(wards);
        }
        catch (Exception ex)
        {
            return Response<List<WardViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
