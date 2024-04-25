namespace Common.Application.Queries.Lookup.InstitutionDesignationQueries.GetInstitutionDesignationById;
public class GetInstitutionDesignationByIdQueryHandler : IRequestHandler<GetInstitutionDesignationByIdQuery, Response<List<InstitutionDesignationViewModel>>>
{
    private IUnitOfWork _unitOfWork;
    private IMapper _mapper;
    public GetInstitutionDesignationByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<List<InstitutionDesignationViewModel>>> Handle(GetInstitutionDesignationByIdQuery request, CancellationToken cancellation)
    {
        var repo = _unitOfWork.Repository<InstitutionDesignation>();
        var resp = await repo.GetAll(x => x.Id == request.id)
            .ProjectTo<InstitutionDesignationViewModel>(_mapper.ConfigurationProvider).ToListAsync();

        if (resp.Count == 0)
            return Response<List<InstitutionDesignationViewModel>>.FailureResponse(Errors.NotFound);
        else
            return Response<List<InstitutionDesignationViewModel>>.SuccessResponse(resp);
    }
}
