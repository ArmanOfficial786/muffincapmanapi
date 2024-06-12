using AutoMapper.QueryableExtensions;
using MutualFund.Application.ViewModels.MutualScheme;
using MutualFund.Application.ViewModels.SchemeViewModels;
using Shared.Domain.Constants;

namespace MutualFund.Application.Queries.SchemeParameterQueries.GetAllSchemeParameter;
public class GetAllSchemeParameterQueryHandler : IRequestHandler<GetAllSchemeParameterQuery, Response<List<SchemeParameterViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllSchemeParameterQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<List<SchemeParameterViewModel>>> Handle(GetAllSchemeParameterQuery request, CancellationToken cancellationToken)
    {
      
        try
        {
            var repo = _unitOfWork.Repository<SchemeParameter>();
            var schemeparameter = await repo
                .GetListAsync<SchemeParameterViewModel>(x => x.ToDate == null, null, true, cancellationToken);
            return Response<List<SchemeParameterViewModel>>.SuccessResponse(schemeparameter);
        }
        catch (Exception ex)
        {
            return Response<List<SchemeParameterViewModel>>.FailureResponse(Errors.Exception(ex));
        }

    }


}
