namespace Common.Application.Queries.Common.GetMunicipalityById;

public class GetMunicipalityByIdHandler : IRequestHandler<GetMunicipalityByIdQuery, Response<List<MunicipalityViewModel>>>
{
    private IUnitOfWork _unitOfWork;
    private IMapper _mapper;
    public GetMunicipalityByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Response<List<MunicipalityViewModel>>> Handle(GetMunicipalityByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var repo = _unitOfWork.Repository<Municipality>();
            var municipalitites = await repo.GetListAsync<MunicipalityViewModel>(x => x.ProvinceId == request.provinceId);
            return Response<List<MunicipalityViewModel>>.SuccessResponse(municipalitites.OrderBy(x => x.Name).ToList());
        }
        catch (Exception ex)
        {
            return Response<List<MunicipalityViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
