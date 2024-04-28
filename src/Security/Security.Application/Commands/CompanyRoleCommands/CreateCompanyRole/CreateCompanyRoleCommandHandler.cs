using AutoMapper;

namespace Security.Application.Commands.CompanyRoleCommands.CreateCompanyRole;
public class CreateCompanyRoleCommandHandler : IRequestHandler<CreateCompanyRoleCommand, Response<RoleViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public CreateCompanyRoleCommandHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ICurrentUserService currentUserService
    )
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Response<RoleViewModel>> Handle(CreateCompanyRoleCommand request, CancellationToken cancellationToken)
    {
        try
        {
            int? companyId = _currentUserService.CompanyId;
            if (companyId != null)
            {
                var companyRepo = _unitOfWork.Repository<Company>();
                Company? entity = companyRepo.GetById(_currentUserService.CompanyId!);

                if (entity != null)
                {
                    Role role = new(request.Name, request.Desc);
                    CompanyRole companyRole = new(role);

                    entity.AddCompanyRole(companyRole);
                    companyRepo.Insert(entity);
                    await _unitOfWork.SaveChangesAsync(cancellationToken);

                    return Response<RoleViewModel>.SuccessResponse(_mapper.Map<RoleViewModel>(entity.RolesForAgent));
                }
            }
            return Response<RoleViewModel>.FailureResponse(Errors.NotFound);
        }
        catch (Exception ex)
        {
            return Response<RoleViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
