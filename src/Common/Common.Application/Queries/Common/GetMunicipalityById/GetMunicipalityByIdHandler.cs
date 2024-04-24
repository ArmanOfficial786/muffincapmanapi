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
        {
            var repo = _unitOfWork.Repository<Municipality>();
            var municipalitites = await repo.GetAll(x => x.ProvinceId == request.provinceId)
                .ProjectTo<MunicipalityViewModel>(_mapper.ConfigurationProvider)
                .ToListAsync();
            if (municipalitites.Count == 0)
                return Response<List<MunicipalityViewModel>>.FailureResponse(Errors.NotFound);
            else
                return Response<List<MunicipalityViewModel>>.SuccessResponse(municipalitites);
        }
    }
}
