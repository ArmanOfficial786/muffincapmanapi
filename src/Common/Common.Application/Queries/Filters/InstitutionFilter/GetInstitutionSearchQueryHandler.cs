namespace Common.Application.Queries.Filters.InstitutionFilter;
internal class GetInstitutionSearchQueryHandler : IRequestHandler<GetInstitutionSearchQuery, Response<List<InstitutionQueryViewModel>>>
{
    public readonly IUnitOfWork _unitOfWork;
    public readonly IMapper _mapper;
    public GetInstitutionSearchQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<List<InstitutionQueryViewModel>>> Handle(GetInstitutionSearchQuery req, CancellationToken cancellationToken)
    {
        try
        {
            var institutionRepo = _unitOfWork.Repository<Institution>();
            var filter = _mapper.Map<Shared.Domain.DTOs.Filter>(req);
            var filterInstituion = await institutionRepo
               .GetPaginatedListAsync(filter, null, cancellationToken);


            var InstitutionListVM = _mapper.Map<List<InstitutionQueryViewModel>>(filterInstituion);
            return Response<List<InstitutionQueryViewModel>>.SuccessResponse(InstitutionListVM);
        }
        catch
        (Exception ex)
        {
            return Response<List<InstitutionQueryViewModel>>.FailureResponse(Errors.Exception(ex));
        }

    }
}
