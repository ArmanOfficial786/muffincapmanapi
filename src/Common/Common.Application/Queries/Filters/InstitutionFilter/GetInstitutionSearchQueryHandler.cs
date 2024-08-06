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
            var institutionDocRepo = _unitOfWork.Repository<InstitutionDocument>();
            var filter = _mapper.Map<Filter>(req);
            PaginatedData<Institution>? filterInstitution = null;
            PaginatedData<InstitutionDocument>? filterInstitutionWithDoc = null;
            foreach (var filterParam in req.Params)
            {
                switch (filterParam.Key.ToLower())
                {
                    case "name":
                        filterInstitution = await institutionRepo
                       .GetPaginatedListAsync(filter, null, cancellationToken);
                        break;

                    case "boid":
                        filterInstitution = await institutionRepo
                      .GetPaginatedListAsync(filter, null, cancellationToken);
                        break;

                    case "pan":
                        filterInstitution = await institutionRepo
                      .GetPaginatedListAsync(filter, null, cancellationToken);
                        break;
                    case "documentno":
                        filterInstitutionWithDoc = await institutionDocRepo
                      .GetPaginatedListAsync(filter, null, cancellationToken);
                        break;
                }
            }
            var InstitutionList = new List<Institution>();

            if ((filterInstitution == null || filterInstitution.Rows.Count == 0) &&
                (filterInstitutionWithDoc == null || filterInstitutionWithDoc.Rows.Count == 0))
            {
                return Response<List<InstitutionQueryViewModel>>.FailureResponse(Errors.NotFound);
            }
            if (filterInstitutionWithDoc != null && filterInstitutionWithDoc.Rows.Count > 0)
            {
                foreach (var institution in filterInstitutionWithDoc.Rows)
                {
                    var institutionDetail = institutionRepo
                        .GetAll(x => x.InstitutionDocuments.Any(a => a.Id == institution.Id), null, x => x.InstitutionAddresses,
                        x => x.InstitutionContacts, x => x.InstitutionContactPersons, x => x.InstitutionDocuments).SingleOrDefault();
                    if (institutionDetail != null)
                    {
                        InstitutionList.Add(institutionDetail);
                    }
                }
            }

            if (filterInstitution != null && filterInstitution.Rows.Count > 0)
            {
                foreach (var institution in filterInstitution.Rows)
                {
                    var institutionDetail = institutionRepo
                        .GetAll(x => x.Id == institution.Id, null, x => x.InstitutionAddresses,
                        x => x.InstitutionDocuments, x => x.InstitutionContacts, x => x.InstitutionContactPersons)
                        .SingleOrDefault();
                    if (institutionDetail != null)
                    {
                        InstitutionList.Add(institutionDetail);
                    }
                }
            }
            var InstitutionListVM = _mapper.Map<List<InstitutionQueryViewModel>>(InstitutionList);
            return Response<List<InstitutionQueryViewModel>>.SuccessResponse(InstitutionListVM);
        }
        catch
        (Exception ex)
        {
            return Response<List<InstitutionQueryViewModel>>.FailureResponse(Errors.Exception(ex));
        }

    }
}
