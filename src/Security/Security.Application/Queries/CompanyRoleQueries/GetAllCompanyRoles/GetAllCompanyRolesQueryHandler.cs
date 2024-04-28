using AutoMapper;
using AutoMapper.QueryableExtensions;

namespace Security.Application.Queries.CompanyRoleQueries.GetAllCompanyRoles;
public class GetAllCompanyRolesQueryHandler : IRequestHandler<GetAllCompanyRolesQuery, Response<List<RoleShortViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetAllCompanyRolesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Response<List<RoleShortViewModel>>> Handle(GetAllCompanyRolesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(0, cancellationToken);
            var companyRolesRepo = _unitOfWork.Repository<CompanyRole>();

            List<RoleShortViewModel> companyRoles = companyRolesRepo
                .GetAll()
                .ProjectTo<RoleShortViewModel>(_mapper.ConfigurationProvider)
                .ToList();
            return Response<List<RoleShortViewModel>>.SuccessResponse(companyRoles);
        }
        catch (Exception ex)
        {
            return Response<List<RoleShortViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
