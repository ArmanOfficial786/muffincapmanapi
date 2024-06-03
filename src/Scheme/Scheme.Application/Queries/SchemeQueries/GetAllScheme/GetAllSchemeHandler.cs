using MutualFund.Application.ViewModels.SchemeViewModels;
using Shared.Domain.Constants;

namespace MutualFund.Application.Queries.SchemeQueries.GetAllScheme;
internal class GetAllSchemeHandler : IRequestHandler<GetAllSchemeQuery, Response<List<SchemeViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllSchemeHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<List<SchemeViewModel>>> Handle(GetAllSchemeQuery request, CancellationToken cancellationToken)
    {
        try
        {
            //var repo = _unitOfWork.Repository<Agent>();
            //var agents = repo.GetAll().ProjectTo<SchemeViewModal>(_mapper.ConfigurationProvider).ToList();
            //await Task.Delay(0, cancellationToken);
            //return Response<List<SchemeViewModal>>.SuccessResponse(agents);
            var repo = _unitOfWork.Repository<Scheme>();
            var scheme = await repo
                .GetListAsync<SchemeViewModel>(x => x.ToDate == null, null, true, cancellationToken);
            return Response<List<SchemeViewModel>>.SuccessResponse(scheme);
        }
        catch (Exception ex)
        {
            return Response<List<SchemeViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
