using AutoMapper.QueryableExtensions;
using MutualFund.Application.Queries.SchemeChargeCommand.GetAllSchemeCharge;
using MutualFund.Application.Queries.SchemeParameterCommand.GetAllSchemeParameter;
using MutualFund.Application.ViewModals.MutualScheme;
using Security.Domain.Entities;

namespace MutualFund.Application.Queries.SchemeParameterQueries.GetAllSchemeParameter;
public  class GetAllSchemeParameterQueryHandler : IRequestHandler<GetAllSchemeParameterQuery, Response<List<SchemeParameterViewModel>>>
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
        var repo = _unitOfWork.Repository<SchemeParameter>();
        List<SchemeParameterViewModel> agents = repo.GetAll().ProjectTo<SchemeParameterViewModel>(_mapper.ConfigurationProvider).ToList();
        await Task.Delay(0, cancellationToken);
        return Response<List<SchemeParameterViewModel>>.SuccessResponse(agents);
    }


}
