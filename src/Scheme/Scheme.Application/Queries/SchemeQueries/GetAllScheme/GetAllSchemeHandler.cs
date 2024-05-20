using AutoMapper.QueryableExtensions;
using MutualFund.Application.ViewModals.SchemeViewModels;
using Security.Domain.Entities;
using Shared.Domain.Constants;

namespace MutualFund.Application.Queries.SchemeQueries.GetAllScheme;
internal class GetAllSchemeHandler : IRequestHandler<GetAllSchemeQuery, Response<List<SchemeViewModal>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllSchemeHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<List<SchemeViewModal>>> Handle(GetAllSchemeQuery request, CancellationToken cancellationToken)
    {
        try
        {
            //var repo = _unitOfWork.Repository<Agent>();
            //var agents = repo.GetAll().ProjectTo<SchemeViewModal>(_mapper.ConfigurationProvider).ToList();
            //await Task.Delay(0, cancellationToken);
            //return Response<List<SchemeViewModal>>.SuccessResponse(agents);
            var repo = _unitOfWork.Repository<Scheme>();
            var scheme = await repo
                .GetListAsync<SchemeViewModal>(x => x.ToDate == null, null, true, cancellationToken);
            return Response<List<SchemeViewModal>>.SuccessResponse(scheme);
        }
        catch (Exception ex)
        {
            return Response<List<SchemeViewModal>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
