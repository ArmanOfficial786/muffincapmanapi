using Shared.Application.ViewModel.CommonViewModels;

namespace Common.Application.Queries.Lookup.InstitutionDesignationQueries.GetInstitutionDesignation;
public class GetInstitutionDesignationQueryHandler : IRequestHandler<GetInstitutionDesignationQuery, Response<List<InstitutionDesignationViewModel>>>
{
    private IUnitOfWork _unitOfWork;
    private IMapper _mapper;
    public GetInstitutionDesignationQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<List<InstitutionDesignationViewModel>>> Handle(GetInstitutionDesignationQuery request, CancellationToken cancellation)
    {
        var repo = _unitOfWork.Repository<InstitutionDesignation>();
        var resp = repo.GetAll()
            .ProjectTo<InstitutionDesignationViewModel>(_mapper.ConfigurationProvider).ToList();
        await Task.Delay(0, cancellation);

        if (resp.Count == 0)
            return Response<List<InstitutionDesignationViewModel>>.FailureResponse(Errors.NotFound);
        else
            return Response<List<InstitutionDesignationViewModel>>.SuccessResponse(resp);
    }
}
