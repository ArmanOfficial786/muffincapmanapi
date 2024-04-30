using AutoMapper;
using AutoMapper.QueryableExtensions;
using Appl = Security.Domain.Entities.Application;

namespace Security.Application.Queries.ApplicationQueries.GetAllApplications;
public class GetAllApplicationsQueryHandler : IRequestHandler<GetAllApplicationsQuery, Response<List<ApplicationViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllApplicationsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Response<List<ApplicationViewModel>>> Handle(GetAllApplicationsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(0, cancellationToken);
            var applicationRepo = _unitOfWork.Repository<Appl>();

            List<ApplicationViewModel> apps = applicationRepo
                .GetAll(null, null, x => x.Modules)
                .ProjectTo<ApplicationViewModel>(_mapper.ConfigurationProvider)
                .ToList();

            return Response<List<ApplicationViewModel>>.SuccessResponse(apps);
        }
        catch (Exception ex)
        {
            return Response<List<ApplicationViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
