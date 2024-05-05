using AutoMapper;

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
            var companyRolesRepo = _unitOfWork.Repository<CompanyRole>();

            RoleViewModel? companyRole = await companyRolesRepo
                .GetSingleOrDefaultAsync<RoleViewModel>(x => x.Id == request.id && x.ToDate == null, true, cancellationToken);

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
