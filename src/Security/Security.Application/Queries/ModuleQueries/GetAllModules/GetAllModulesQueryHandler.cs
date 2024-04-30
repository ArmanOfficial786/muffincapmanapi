using AutoMapper;
using AutoMapper.QueryableExtensions;

namespace Security.Application.Queries.ModuleQueries.GetAllModules;
internal class GetAllModulesQueryHandler : IRequestHandler<GetAllModulesQuery, Response<List<ModuleViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetAllModulesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Response<List<ModuleViewModel>>> Handle(GetAllModulesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(0, cancellationToken);
            var moduleRepo = _unitOfWork.Repository<Module>();
            List<ModuleViewModel> modules = moduleRepo
                .GetAll(null, null, x => x.Application)
                .ProjectTo<ModuleViewModel>(_mapper.ConfigurationProvider)
                .ToList();

            return Response<List<ModuleViewModel>>.SuccessResponse(modules);

        }
        catch (Exception ex)
        {
            return Response<List<ModuleViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
