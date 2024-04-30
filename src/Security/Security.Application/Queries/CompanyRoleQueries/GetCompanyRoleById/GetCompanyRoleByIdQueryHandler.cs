using AutoMapper;
using AutoMapper.QueryableExtensions;

namespace Security.Application.Queries.CompanyRoleQueries.GetCompanyRoleById;
public class GetCompanyRoleByIdQueryHandler : IRequestHandler<GetCompanyRoleByIdQuery, Response<RoleViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetCompanyRoleByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Response<RoleViewModel>> Handle(GetCompanyRoleByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(0, cancellationToken);
            var companyRolesRepo = _unitOfWork.Repository<CompanyRole>();

            RoleViewModel? companyRole = companyRolesRepo
                .GetAll(x => x.Id == request.id && x.ToDate == null, null, x => x.Role)
                .ProjectTo<RoleViewModel>(_mapper.ConfigurationProvider)
                .FirstOrDefault();

            if (companyRole == null)
            {
                return Response<RoleViewModel>.FailureResponse(Errors.NotFound);
            }

            return Response<RoleViewModel>.SuccessResponse(_mapper.Map<RoleViewModel>(companyRole));
        }
        catch (Exception ex)
        {
            return Response<RoleViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
