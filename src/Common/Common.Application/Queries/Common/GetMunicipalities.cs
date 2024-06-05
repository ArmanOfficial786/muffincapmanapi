namespace Common.Application.Queries.Common;
public record GetMunicipalityQuery : IRequest<Response<List<MunicipalityViewModel>>>;
public class GetMunicipalitiesHandler : IRequestHandler<GetMunicipalityQuery, Response<List<MunicipalityViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetMunicipalitiesHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }


    public async Task<Response<List<MunicipalityViewModel>>> Handle(GetMunicipalityQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var repo = _unitOfWork.Repository<Municipality>();
            await Task.Delay(0, cancellationToken);
            var municipalities = repo.GetAll();
            var municipalitiesVM = _mapper.Map<List<MunicipalityViewModel>>(municipalities);
            if (municipalitiesVM == null)
            {
                return Response<List<MunicipalityViewModel>>.FailureResponse(Errors.NotFound);
            }
            return Response<List<MunicipalityViewModel>>.SuccessResponse(municipalitiesVM);

        }
        catch (Exception ex)
        {
            return Response<List<MunicipalityViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
